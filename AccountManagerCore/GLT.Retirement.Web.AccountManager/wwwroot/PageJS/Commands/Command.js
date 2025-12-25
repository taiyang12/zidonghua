var YIMIAO = 0;
var JUEY = 0;
var QUCHONG = 0;
var ID = 0;
var Kind;
var KindLine;
layui.use(['jquery', 'form', 'laydate', 'xmSelect', 'RequestTool', 'LayerTool', 'upload'], function () {
    var form = layui.form,
        $ = layui.$,
        laydate = layui.laydate,
        layer = layui.layer,
        xmSelect = layui.xmSelect,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool,
        upload = layui.upload;

    var postData = {};//最终提交只能获取最后一个表单的数据，所以定义全局数组保存表单数据
    let act = layui.url().search.act;
    let parentId = layui.url().search.parentId;
    let context = decodeURIComponent(layui.url().search.context);
    let imgpath = "";

    $("#mingling").hide();

    form.on('select(CommandType)', function (data) {
        var elem = data.elem; // 获得 select 原始 DOM 对象

        var value = data.value; // 获得被选中的值

        var othis = data.othis; // 获得 select 元素被替换后的 jQuery 对象

        if (value == "2" || value == "3") {
            $("#mingling").show();
        }
        else {
            $("#mingling").hide();
        }
    });
    form.render();  //重新渲染表单

    form.on('submit(saveBtn)', function (data) {
        var addCallBack = function (data) {
            if (data.Succeed) {
                close();
            }
            else {
                LayerTool.ShowSuccessMessage(data.msg, false, null);
                return false;
            }
        }
        data.field.MachineID = parentId;
        data.field.SeriesNo = context;
        data.field.ImgUrl = imgpath;
        if (act != null && typeof (act) != undefined && act != '') {
            data.field.ID = act;
        }
        RequestTool.PostRequest('/TestCommand/SaveCommands', JSON.stringify(data.field), addCallBack, "submit");
        return false;
    });

    //附件上传
    function uploadFile(elem, FileListId, zhengjianname) {
        upload.render({
            elem: elem,
            number: 1,
            url: '/Upload/UploadFiles',
            size: 10240,
            done: function (res) {
                if (res.Succeed) {
                    $("#file_list_pinggu").text("上传成功");
                    imgpath = res.data[0];
                }
            },
            data: {
                ModuleName: zhengjianname,
                FunctionName: zhengjianname
            },
            accept: 'file'
        });
    }
    uploadFile('#file_btn_pinggu', '#file_list_pinggu', '附件');
    function close() {
        layer.msg('成功', { icon: 1 });
        var iframeIndex = parent.layer.getFrameIndex(window.name);
        parent.layer.close(iframeIndex);
        var iframes = top.$(".layui-show>iframe");
        if (iframes.length > 0) {
            iframes[0].contentWindow.$('button[lay-filter="data-search-btn"]').click();
        }
    }

    ///修改
    if (act != null && typeof (act) != undefined && act != '') {
        var addCallBack = function (data) {
            if (data.Succeed) {
                var cmd = data.data;
                form.val('adminform', cmd);
                if (cmd.CommandType == 1) {
                    $("#mingling").hide();
                }
                if (cmd.CommandType == 2) {
                    $("#mingling").show();
                }
                form.render();  //重新渲染表单
            }
            else {
                LayerTool.ShowSuccessMessage(data.msg, false, null);
                return false;
            }
        }

        RequestTool.PostRequest('/TestCommand/GetOneAct?Key=' + act, {}, addCallBack, "submit");
    };

    $('#closeBtn').click(function () {
        close();
    });
    form.on('submit(closeBtn)', function (data) {
        close();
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