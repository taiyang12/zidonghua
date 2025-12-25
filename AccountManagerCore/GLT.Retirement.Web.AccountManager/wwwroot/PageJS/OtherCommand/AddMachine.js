var YLCheck = 0;
var MeiRongCheck = 0;
var ShoppingCheck = 0;
layui.use(['jquery', 'form', 'laydate', 'xmSelect', 'RequestTool', 'LayerTool'], function () {
    var form = layui.form,
        $ = layui.$,
        laydate = layui.laydate,
        layer = layui.layer,
        xmSelect = layui.xmSelect,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    var postData = {};//

    let Machine = layui.url().search.Machine;
    form.render();  //重新渲染表单

    //监听提交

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
        if (Machine != null && typeof (Machine) != undefined && Machine != '') {
            data.field.ID = Machine;
        }
        RequestTool.PostRequest('/OtherCommand/SaveOtherMac', JSON.stringify(data.field), addCallBack, "submit");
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

    if (Machine != null && typeof (Machine) != undefined && Machine != '') {
        $.ajax({
            type: 'POST',
            url: '/OtherCommand/GetOneMachine?Key=' + Machine,
            contentType: 'application/json',
            dataType: 'json',
            success: function (data) {
                form.val('adminform', data.data);
            },
            error: function () {
                layer.msg('失败');
            }
        });
        return false;
    }
});