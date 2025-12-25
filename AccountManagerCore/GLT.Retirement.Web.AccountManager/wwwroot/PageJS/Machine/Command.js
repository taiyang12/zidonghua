var YIMIAO = 0;
var JUEY = 0;
var QUCHONG = 0;
var ID = 0;
var Kind;
var KindLine;
layui.use(['jquery', 'form', 'laydate', 'RequestTool', 'LayerTool'], function () {
    var form = layui.form,
        $ = layui.$,
        laydate = layui.laydate,
        layer = layui.layer,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    var postData = {};//最终提交只能获取最后一个表单的数据，所以定义全局数组保存表单数据
    let act = layui.url().search.act;
    let Machine = layui.url().search.Machine;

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
        data.field.MachineID = Machine;
        if (act != null && typeof (act) != undefined && act != '') {
            data.field.ID = act;
        }
        RequestTool.PostRequest('/TestCommand/SaveCommands', JSON.stringify(data.field), addCallBack, "submit");
        return false;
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

    ///修改
    if (act != null && typeof (act) != undefined && act != '') {
        var addCallBack = function (data) {
            if (data.Succeed) {
                var animal = data.data;
                form.val('adminform', animal);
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