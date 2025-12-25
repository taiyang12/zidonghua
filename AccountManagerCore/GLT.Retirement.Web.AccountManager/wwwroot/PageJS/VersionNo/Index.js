var columns;
layui.use(['jquery', 'form', 'table', 'layer', 'laydate', 'RequestTool', 'LayerTool', 'upload', 'element'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        laydate = layui.laydate,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool,
        upload = layui.upload,
        element = layui.element;
    var resultDiv = document.getElementById('result');

    $('#upload-container').click(function (event) {
        $("#picker").find('input').click();
    });

    //var uploader = WebUploader.create({
    //    auto: true,// 选完文件后，是否自动上传。
    //    swf: '~/js/webuploader/Uploader.swf',// swf文件路径
    //    server: '/Upload/UploadVersionFiles',
    //    dnd: '#upload-container',
    //    pick: '#filePicker',// 内部根据当前运行是创建，可能是input元素，也可能是flash. 这里是div的id
    //    multiple: true, // 选择多个
    //    chunked: true,// 开起分片上传。
    //    threads: 5, // 上传并发数。允许同时最大上传进程数。
    //    method: 'POST', // 文件上传方式，POST或者GET。
    //    fileSizeLimit: 1024 * 1024 * 100 * 100, //验证文件总大小是否超出限制, 超出则不允许加入队列。
    //    fileSingleSizeLimit: 1024 * 1024 * 100, //验证单个文件大小是否超出限制, 超出则不允许加入队列。
    //    fileVal: 'file', // [默认值：'file'] 设置文件上传域的name。
    //});
    //// 初始化WebUploader
    var uploader = WebUploader.create({
        swf: '~/js/webuploader/Uploader.swf',

        // 文件接收服务端
        server: '/Upload/FileSave',

        // 选择文件的按钮
        pick: '#picker',

        // 不压缩image, 默认如果是jpeg，文件上传前会压缩一把再上传！
        resize: false,

        // 文件上传方式
        method: 'POST',

        // 文件上传域名称
        fileVal: 'file',

        // 单个文件大小限制，单位字节
        fileSingleSizeLimit: 200 * 1024 * 1024, // 200MB

        // 自动上传
        auto: false,

        // 分片上传
        chunked: true,
        chunkSize: 5 * 1024 * 1024, // 5MB分片
        threads: 3 // 并发上传线程数
    });

    // 文件加入队列事件
    uploader.on('fileQueued', function (file) {

        // 显示文件信息
        document.getElementById('fileName').textContent = file.name;
        document.getElementById('fileSize').textContent = formatFileSize(file.size);
        document.getElementById('fileInfo').style.display = 'block';

        // 显示上传按钮
        document.getElementById('uploadBtn').style.display = 'inline-block';
        document.getElementById('cancelBtn').style.display = 'inline-block';

        // 重置进度
        resetProgress();

        layer.msg('文件已加入队列，点击"开始上传"按钮上传');
    });

    // 文件验证失败事件
    uploader.on('error', function (type) {
        if (type === 'F_EXCEED_SIZE') {
            layer.msg('文件大小不能超过200MB');
        } else if (type === 'Q_TYPE_DENIED') {
            layer.msg('只支持ZIP格式的文件');
        } else {
            layer.msg('文件选择错误: ' + type);
        }
    });

    // 上传进度事件
    uploader.on('uploadProgress', function (file, percentage) {
        var percent = Math.round(percentage * 100);
        updateProgress(percent, file.size * percentage, file.size);
    });

    // 上传开始事件
    uploader.on('uploadStart', function (file) {
        document.getElementById('progressContainer').style.display = 'block';
        document.getElementById('uploadBtn').style.display = 'none';
        layer.msg('开始上传...', { time: 1000 });
    });

    // 上传成功事件
    uploader.on('uploadSuccess', function (file, response) {
        if (response.success) {
            layer.msg('上传成功！');
        
        } else {
            layer.msg('上传失败: ' + response.message);
            resultDiv.innerHTML = '<div class="layui-bg-red" style="padding: 10px; border-radius: 3px;">' +
                '<strong>上传失败!</strong><br>' + response.message +
                '</div>';
        }
    });

    // 上传完成事件
    uploader.on('uploadComplete', function (file) {
        resetUI();
    });

    // 上传错误事件
    uploader.on('uploadError', function (file, reason) {
        var errorMsg = '上传失败';

        if (reason === 'abort') {
            errorMsg = '上传已取消';
        } else if (reason && reason.status === 413) {
            errorMsg = '文件太大，服务器拒绝接收';
        } else if (reason && reason.status === 0) {
            errorMsg = '网络连接错误，请检查网络连接';
        } else if (reason && reason.status) {
            errorMsg = '服务器错误: ' + reason.status;
        }

        layer.msg(errorMsg);
        resultDiv.innerHTML = '<div class="layui-bg-red" style="padding: 10px; border-radius: 3px;">' +
            '<strong>上传失败!</strong><br>' + errorMsg +
            '</div>';
    });

    // 开始上传按钮点击事件
    document.getElementById('uploadBtn').addEventListener('click', function () {
        if (uploader.getFiles().length === 0) {
            layer.msg('请先选择文件');
            return;
        }
        uploader.upload();
    });

    // 取消上传按钮点击事件
    document.getElementById('cancelBtn').addEventListener('click', function () {
        uploader.stop();
        layer.msg('上传已取消');
        resetUI();
    });

    // 更新进度显示
    function updateProgress(percent, loaded, total) {
        var progressBar = document.getElementById('progressBar');
        var progressText = document.getElementById('progressText');
        var speedInfo = document.getElementById('speedInfo');

        progressBar.setAttribute('lay-percent', percent + '%');
        element.progress('uploadProgress', percent + '%');
        progressText.textContent = '上传中: ' + percent + '%';

        // 计算上传速度
        var currentTime = new Date().getTime();
        var timeDiff = (currentTime - window.startTime) / 1000; // 秒
        if (timeDiff > 0) {
            var speed = loaded / timeDiff; // 字节/秒
            speedInfo.textContent = '速度: ' + formatSpeed(speed) +
                ' | 已上传: ' + formatFileSize(loaded) +
                ' / ' + formatFileSize(total);
        }
    }

    // 重置进度
    function resetProgress() {
        var progressBar = document.getElementById('progressBar');
        var progressText = document.getElementById('progressText');
        var speedInfo = document.getElementById('speedInfo');

        progressBar.setAttribute('lay-percent', '0%');
        element.progress('uploadProgress', '0%');
        progressText.textContent = '准备上传...';
        speedInfo.textContent = '';
        window.startTime = new Date().getTime();
    }

    // 重置UI
    function resetUI() {
        document.getElementById('uploadBtn').style.display = 'inline-block';
        document.getElementById('cancelBtn').style.display = 'none';
        document.getElementById('progressContainer').style.display = 'none';
        document.getElementById('fileInfo').style.display = 'none';

        // 清空文件队列
        uploader.reset();
    }

    // 格式化文件大小
    function formatFileSize(bytes) {
        if (bytes === 0) return '0 B';
        var k = 1024;
        var sizes = ['B', 'KB', 'MB', 'GB'];
        var i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }

    // 格式化速度
    function formatSpeed(bytesPerSecond) {
        if (bytesPerSecond === 0) return '0 B/s';
        var k = 1024;
        var sizes = ['B/s', 'KB/s', 'MB/s', 'GB/s'];
        var i = Math.floor(Math.log(bytesPerSecond) / Math.log(k));
        return parseFloat((bytesPerSecond / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }
    ////附件上传
    //function uploadFile(elem, FileListId, zhengjianname) {
    //    upload.render({
    //        elem: elem,
    //        number: 1,
    //        url: '/Upload/UploadVersionFiles',
    //        size: 1024 * 100,
    //        done: function (res) {
    //            if (res.Succeed) {
    //                $("#file_list_pinggu").text("上传成功");
    //                imgpath = res.data[0];
    //            }
    //        },
    //        data: {
    //            ModuleName: zhengjianname,
    //            FunctionName: zhengjianname
    //        },
    //        accept: 'file'
    //    });
    //}
    //uploadFile('#file_btn_pinggu', '#file_list_pinggu', '附件');
    //let selectedFile = null;
    //let chunkSize = 2 * 1024 * 1024; // 分片大小设置为2MB
    //let uploadUrl = '/api/upload'; // 上传接口地址，请根据实际情况修改
    //let imgpath = "";
    //var startTime = null;

    //// 修复文件选择逻辑
    //var uploadInst = upload.render({
    //    elem: '#selectFile',
    //    auto: false,
    //    accept: 'file',
    //    choose: function (obj) {
    //        // 预览文件
    //        obj.preview(function (index, file, result) {
    //            // 正确获取文件对象
    //            selectedFile = file;
    //            $('#fileName').text(file.name);
    //            $('#fileSize').text(formatFileSize(file.size));
    //            $('#fileInfo').show();
    //            $('#uploadBtn').prop('disabled', false);
    //            $('#progressContainer').hide();
    //            $('#resultContainer').hide();
    //            $('#errorMessage').hide();
    //        });
    //    }
    //});

    //// 上传按钮点击事件
    //$('#uploadBtn').click(function () {
    //    if (!selectedFile) {
    //        showError('请先选择文件');
    //        return;
    //    }

    //    // 重置进度
    //    element.progress('progress', '0%');
    //    $('#progressContainer').show();
    //    $('#resultContainer').hide();
    //    $('#errorMessage').hide();

    //    // 开始计时
    //    startTime = new Date();

    //    // 创建FormData并添加文件
    //    var formData = new FormData();
    //    formData.append('file', selectedFile); // 确保字段名为'file'
    //    console.log(formData);
    //    // 发送AJAX请求
    //    $.ajax({
    //        url: '/Upload/UploadVersionFiles', // 后端API地址
    //        type: 'POST',
    //        data: formData,
    //        processData: false, // 必须设置为false
    //        contentType: false, // 必须设置为false
    //        xhr: function () {
    //            var xhr = new XMLHttpRequest();

    //            // 进度事件处理
    //            xhr.upload.addEventListener('progress', function (e) {
    //                if (e.lengthComputable) {
    //                    var percent = Math.round((e.loaded / e.total) * 100);
    //                    element.progress('progress', percent + '%');

    //                    // 计算上传速度和剩余时间
    //                    var elapsed = (new Date() - startTime) / 1000; // 秒
    //                    var speed = e.loaded / elapsed; // 字节/秒
    //                    var remaining = (e.total - e.loaded) / speed; // 秒

    //                    $('#uploadSpeed').text('速度: ' + formatSpeed(speed));
    //                    $('#timeRemaining').text('剩余时间: ' + formatTime(remaining));
    //                }
    //            }, false);

    //            return xhr;
    //        },
    //        success: function (res) {
    //            if (res && res.success) {
    //                $('#resultMessage').text('状态: ' + res.message);
    //                $('#resultFileName').text('文件名: ' + res.fileName);
    //                $('#resultFileSize').text('文件大小: ' + formatFileSize(res.fileSize));
    //                $('#resultPath').text('保存路径: ' + res.savedPath);
    //                $('#resultContainer').show();
    //            } else {
    //                showError(res.message || '上传失败');
    //            }
    //        },
    //        error: function (xhr) {
    //            var errorMsg = '上传失败';
    //            try {
    //                var res = JSON.parse(xhr.responseText);
    //                errorMsg = res.message || errorMsg;
    //            } catch (e) {
    //                if (xhr.status === 0) {
    //                    errorMsg = '网络连接错误';
    //                } else if (xhr.status === 413) {
    //                    errorMsg = '文件太大，超过服务器限制';
    //                }
    //            }
    //            showError(errorMsg);
    //        }
    //    });
    //});

    //// 显示错误信息
    //function showError(message) {
    //    $('#errorMessage').text('错误: ' + message).show();
    //    $('#progressContainer').hide();
    //}

    //// 格式化文件大小
    //function formatFileSize(bytes) {
    //    if (bytes === 0) return '0 Bytes';
    //    var k = 1024;
    //    var sizes = ['Bytes', 'KB', 'MB', 'GB'];
    //    var i = Math.floor(Math.log(bytes) / Math.log(k));
    //    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    //}

    //// 格式化上传速度
    //function formatSpeed(bytesPerSecond) {
    //    if (bytesPerSecond < 1024) {
    //        return bytesPerSecond.toFixed(2) + ' B/s';
    //    } else if (bytesPerSecond < 1024 * 1024) {
    //        return (bytesPerSecond / 1024).toFixed(2) + ' KB/s';
    //    } else {
    //        return (bytesPerSecond / (1024 * 1024)).toFixed(2) + ' MB/s';
    //    }
    //}

    //// 格式化剩余时间
    //function formatTime(seconds) {
    //    if (seconds < 60) {
    //        return seconds.toFixed(0) + '秒';
    //    } else if (seconds < 3600) {
    //        return (seconds / 60).toFixed(0) + '分钟';
    //    } else {
    //        return (seconds / 3600).toFixed(1) + '小时';
    //    }
    //}
    //附件上传
    //function uploadFile(elem, FileListId, zhengjianname) {
    //    upload.render({
    //        elem: elem,
    //        number: 1,
    //        url: '/Upload/UploadVersionFiles',
    //        size: 202400,
    //        done: function (res) {
    //            if (res.Succeed) {
    //                $("#file_list_pinggu").text("上传成功");
    //                imgpath = res.data[0];
    //            }
    //        },
    //        data: {
    //            ModuleName: zhengjianname,
    //            FunctionName: zhengjianname
    //        },
    //        accept: 'file'
    //    });
    //}
    //uploadFile('#file_btn_pinggu', '#file_list_pinggu', '附件');
    var defaultDate = new Date(); // 当前日期
    laydate.render({
        elem: '#DateSea',
        range: ['#StartTime', '#EndTime'],
        rangeLinked: true, // 开启日期范围选择时的区间联动标注模式 ---  2.8+ 新增
    });

    // 为#TimeFrom设置默认值
    laydate.render({
        elem: '#StartTime',
        value: dateAddDate(defaultDate, -30), // 设置默认值
    });

    // 为#TimeTo设置默认值
    laydate.render({
        elem: '#EndTime',
        value: defaultDate, // 设置默认值
    });

    Table.render({
        elem: '#VersionTable',
        url: '/VersionNo/GetVersionData',
        toolbar: '#toolbar',
        cellMinWidth: 100,//最小宽度
        contentType: 'application/json',
        method: 'post',
        dataType: 'json',
        limit: 10,
        page: true,
        skin: 'line',
        even: true,
        skin: 'nob',// 无边框风格
        size: 'lg',// 大尺寸
        defaultToolbar: ['', ''],
        cols: [[//列配置对象
            { title: '版本号', field: 'Version', align: 'center' },
            { title: '版本说明', field: 'Description', align: 'center' },
            { title: '发布时间', field: 'SendTime', align: 'center' },
            { field: "AccountID", title: "序号", hide: "true" }
        ]],
        done: function () {
        }
    });

    Table.on('row(VersionTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    Table.on('toolbar(VersionTableFilter)', function (obj) {
        var data = Table.checkStatus('VersionTable')
        var id = data.data.length > 0 ? data.data[0].id : 0;
        const ev = obj.event;
        switch (true) {
            case ev == "TABLE_SEARCH":
                var _that = $("#searchField");
                if (_that.hasClass("layui-hide")) {
                    _that.removeClass('layui-hide');
                } else {
                    _that.addClass('layui-hide');
                }
                break;
            case ev == "add":

                // 重置清空
                $("#VersionInfo")[0].reset();
                layui.form.render();
                Rootid = "0";//主节点ID
                var index = layer.open({
                    title: '新增版本',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['50%', '60%'],
                    content: $('#VersionForm'),
                });
                return false;
                break;
        }
    });

    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {

        //执行搜索重载
        Table.reload('VersionTable', {
            page: {
                curr: 1
            }
            , where: {
                Version: data.field.Version,
                StartTime: $('#StartTime').val(),
                EndTime: $('#EndTime').val(),
                Description: $('#Description').val(),
            }
        }, 'data');
        return false;
    });
    form.on('submit(saveBtn)', function (data) {
        var addCallBack = function (data) {
            if (data.Succeed) {
                layer.closeAll();
                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                layer.msg('成功');
            }
            else {
                LayerTool.ShowSuccessMessage(data.msg, false, null);
                return false;
            }
        }

        RequestTool.PostRequest('/VersionNo/SaveVersion', JSON.stringify(data.field), addCallBack, "submit");
        return false;
    });

    $('#closeBtn').click(function () {
        layer.closeAll();
    });

    function close() {
        layer.msg('成功', { icon: 1 });
        var iframeIndex = parent.layer.getFrameIndex(window.name);
        parent.layer.close(iframeIndex);
        var iframes = top.$(".layui-show>iframe");
        if (iframes.length > 0) {
            iframes[0].contentWindow.$('button[lay-filter="data-search-btn"]').click();
        }
    }
});