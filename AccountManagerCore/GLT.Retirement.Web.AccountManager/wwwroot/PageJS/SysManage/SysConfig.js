var columns;
layui.use(['jquery', 'form', 'table', 'layer', 'RequestTool', 'LayerTool',], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    var Rootid;
    var whereData = {
        Name: $("#Name").val()
    };
    Table.render({
        elem: '#SysConfigTable',
        url: '/SysManager/GetSysConfigDataGrid',
        toolbar: '#toolbar',
        cellMinWidth: 100,//最小宽度
        method: 'post',
        defaultToolbar: ['', ''],
        cols: [[
            { type: "radio", width: 50 },
            { field: "ID", title: "序号", width: 150, hide: "true" },
            { title: '参数名称', field: 'ConfigName', align: 'center' },
            { title: '参数值', field: 'ConfigValue', align: 'center' },
            { title: '说明', field: 'Remark', align: 'center' }
        ]],
        limits: [10, 15, 20, 25, 50, 100],
        limit: 10,
        page: true,
        skin: 'line'
    });
    Table.on('row(SysConfigTableFilter)', function (obj) {
        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');
        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });
    Table.on('toolbar(SysConfigTableFilter)', function (obj) {
        var data = Table.checkStatus('SysConfigTable')
        var id = data.data.length > 0 ? data.data[0].ConfigID : 0;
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
            case ev == "edit":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                var index = layer.open({
                    title: '编辑',
                    type: 1,
                    skin: 'layui-layer-molv', //样式类名
                    shade: 0.2,
                    maxmin: false,
                    shadeClose: false,
                    area: ['60%', '30%'],
                    content: $('#UserForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        $('#Name').val(data.data[0].ConfigValue);
                        Rootid = data.data[0].ID;
                        form.render();  //重新渲染表单
                    },
                });
                $(window).on("resize", function () {
                    layer.full(index);
                });
                return false;
                break;
        }
    });
    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {
        //执行搜索重载
        Table.reload('SysConfigTable', {
            page: {
                curr: 1
            }
            , where: {
                jObject: data.field.SerchName
            }
        }, 'data');
        return false;
    });
    //监听提交
    form.on('submit(ConfiigSub)', function (data) {
        let postdata = {
            ConfigValue: data.field.Name,
            ID: Rootid
        };
        //提交 
        var addCallBack = function (data) {

            if (data.Succeed) {
                layer.alert("成功!", {
                    skin: 'layui-layer-molv' //样式类名
                    , closeBtn: 0
                });
                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                layer.closeAll();
            }
            else {
                layer.alert(data.msg, {
                    skin: 'layui-layer-molv' //样式类名
                    , closeBtn: 0
                });
                return false;
            }
            //解除禁用
        }
        RequestTool.PostRequest('/SysManager/EditConfig', postdata, addCallBack, "abc");


        return false;
    });
});