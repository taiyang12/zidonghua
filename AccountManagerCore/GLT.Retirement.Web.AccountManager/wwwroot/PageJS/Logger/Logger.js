var columns;
layui.use(['jquery', 'form', 'table', 'layer', 'laydate', 'RequestTool', 'LayerTool', 'soulTable'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        laydate = layui.laydate,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool,
        soulTable = layui.soulTable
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

    var whereData = {
        LogContent: $('#LogContent').val(),
        StartTime: $('#StartTime').val(),
        EndTime: $('#EndTime').val(),
    };
    form.on('input-affix(searchUser)', function (data) {
        var elem = data.elem; // 输入框
        var value = elem.value; // 输入框的值

        setting = { title: "选择用户", content: '/SelectControl/SelectUser', area: ["70%", "80%"] };
        LayerTool.OpenChildrenPage(setting, Show);
    });
    function Show() { }
    Table.render({
        elem: '#LogTable',
        url: '/Logger/GetLogDataGrid',
        toolbar: '#toolbar',
        cellMinWidth: 100,//最小宽度
        where: {
            PlanSNCode: $('#PlanSNCode').val(),
            StartTime: $('#StartTime').val(),
            EndTime: $('#EndTime').val(),
            WorkNo: $('#BillNo').val(),
            UserName: $('#UserID').val(),
        },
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

            {
                title: '', width: 80, collapse: true, children: function (row) {
                    return [
                        {
                            title: '日志内容'
                            , url: '/Logger/LogDetail'
                            , height: 400
                            , limit: 20
                            , method: 'post'
                            , page: true

                            //, toolbar: '<div><a class="layui-btn layui-btn-sm layui-btn-radius" lay-event="reload"><i class="layui-icon layui-icon-refresh"></i>重载</a><a class="layui-btn layui-btn-normal layui-btn-sm layui-btn-radius" lay-event="addanimal"><i class="layui-icon layui-icon-add-1"></i>新建型号</a><a class="layui-btn layui-btn-sm layui-btn-warm layui-btn-radius" lay-event="close"><i class="layui-icon layui-icon-logout"></i>关闭</a></div>'
                            , where: function (row) {
                                var params = {
                                    WorkNo: row.WorkNo,
                                    PlanSNCode: row.PlanSNCode
                                }
                                return params
                            }
                            , cols: [[

                                { title: '指令名称', field: 'Command', align: 'center' },
                                { title: '发送指令', field: 'CommandName', align: 'center' },
                                { title: '返回内容', field: 'BackResult', align: 'center' },
                                {
                                    title: '测试结果', field: 'IsOk', align: 'center', templet: function (d) {
                                        return d.IsOk == 1 ? '<span class="layui-badge layui-bg-green">成功</span>' : '<span class="layui-badge layui-bg-red">失败</span>';
                                    }
                                },
                                { title: '测试时间', field: 'Time', align: 'center' },
                            ]]
                        }]
                }
            },
            { title: '单据编码', field: 'WorkNo', align: 'center' },
            { title: 'SN码', field: 'PlanSNCode', align: 'center' },
            { title: '设备名称', field: 'MachineName', align: 'center' },
            //{ title: '指令名称', field: 'Command', align: 'center' },
            //{ title: '发送指令', field: 'CommandName', align: 'center' },
            { title: '测试人', field: 'UserName', align: 'center' },
            { title: '测试时间', field: 'SendTime', align: 'center' },
            //{ title: '返回内容', field: 'BackResult', align: 'center' },
            { title: '操作', fixed: 'right', toolbar: '#tool' },
            { field: "ID", title: "序号", hide: "true" }
        ]],
        done: function () {
            soulTable.render(this)
        }
    });

    Table.on('row(LogTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    // 触发单元格工具事件
    Table.on('tool(LogTableFilter)', function (obj) { // 双击 toolDouble
        var data = obj.data; // 获得当前行数据

        // console.log(obj)
        if (obj.event === 'ImpWord') {
            var addCallBack = function (res) {
                if (res.Succeed) {
                    const blob = base64TowordBlob(res.data.FileContents);
                    const url = URL.createObjectURL(blob);
                    const a = document.createElement('a');
                    a.href = url;
                    a.download = res.data.FileDownloadName; // 设置下载文件名

                    //a.download = '病历报告.docx'; // 设置下载文件名
                    document.body.appendChild(a);
                    a.click();
                    document.body.removeChild(a); // 下载后移除链接元
                }
                else {
                    return false;
                }
            }
            RequestTool.PostRequest('/ImpExp/GetWord?WordNo=' + data.WorkNo + '&SNCode=' + data.PlanSNCode, {}, addCallBack);
        }
    });
    Table.on('toolbar(LogTableFilter)', function (obj) {
        var data = Table.checkStatus('LogTable')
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
            case ev == "ImpWord":
                if (obj.event === 'ImpWord') {
                    if ($('#BillNo').val() == "" || $('#BillNo').val() == null) {
                        layer.alert('请填写单据编码', {
                            title: "提示",
                            skin: 'layui-layer-molv' //样式类名
                            , closeBtn: 0
                        });
                        return;
                    }
                    if ($('#PlanSNCode').val() == "" || $('#PlanSNCode').val() == null) {
                        layer.alert('请填写测试SN码', {
                            title: "提示",
                            skin: 'layui-layer-molv' //样式类名
                            , closeBtn: 0
                        });
                        return;
                    }
                    var addCallBack = function (res) {
                        if (res.Succeed) {
                            const blob = base64TowordBlob(res.data.FileContents);
                            const url = URL.createObjectURL(blob);
                            const a = document.createElement('a');
                            a.href = url;

                            a.download = res.data.FileDownloadName; // 设置下载文件名
                            document.body.appendChild(a);
                            a.click();
                            document.body.removeChild(a); // 下载后移除链接元
                        }
                        else {
                            layer.alert(res.msg, {
                                title: "提示",
                                skin: 'layui-layer-molv' //样式类名
                                , closeBtn: 0
                            });
                            return;
                            return false;
                        }
                    }
                    RequestTool.PostRequest('/ImpExp/GetWord?WordNo=' + $('#BillNo').val() + '&SNCode=' + $('#PlanSNCode').val(), {}, addCallBack);
                }
                return false;
                break;
        }
    });
    form.on('radio(LogRangeFilter)', function (data) {
        if (data.value != "1") {
            $('#LogTime').val('');
        }
    });

    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {
        let para = {
            LogContent: data.field.LogContent,
            StartTime: $('#StartTime').val(),
            EndTime: $('#EndTime').val(),

            //LogRange: $('input[name="LogRange"]:checked').val(),
        };

        //执行搜索重载
        Table.reload('LogTable', {
            page: {
                curr: 1
            }
            , where: {
                PlanSNCode: data.field.PlanSNCode,
                StartTime: $('#StartTime').val(),
                EndTime: $('#EndTime').val(),
                WorkNo: $('#BillNo').val(),
                UserName: $('#UserID').val(),
            }
        }, 'data');
        return false;
    });

    form.on('submit(LogClose)', function (data) {
        layer.closeAll();
        return false;
    });
});