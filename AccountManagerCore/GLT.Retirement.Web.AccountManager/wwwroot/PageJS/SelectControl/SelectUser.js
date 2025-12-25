layui.use(['jquery', 'form', 'table', 'layer'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table;

    Table.render({
        elem: '#currentTableId',
        url: '/SelectControl/GetUser',
        defaultToolbar: ['', ''],
        cellMinWidth: 100,//最小宽度
        contentType: 'application/json',
        method: 'post',
        dataType: 'json',
        page: true,
        cols: [[
            { field: 'button', title: '操作', toolbar: "#bar" },
            { field: "UserID", title: "序号", hide: "true" },
            { title: '用户名', field: 'UserCode', align: 'center' },
            { title: '姓名', field: 'UserName', align: 'center' },
            { title: '性别', field: 'UserGender', align: 'center', width: 10, templet: function (d) { return sexIntFormatter(d.UserGender) } },
            { title: '手机号', field: 'UserMobile', align: 'center' },
            { title: '身份证', field: 'UserIDCard', align: 'center', hide: true },
            { title: '地址', field: 'UserAddress', align: 'center', hide: true },
            { title: '邮箱', field: 'UserMail', align: 'center', hide: true },
            { title: '状态', field: 'UserState', align: 'center', templet: function (d) { return StateNoFormatter(d.UserState) } },
        ]],
        limits: [10, 15, 20, 25, 50, 100],
        limit: 10,
        even: true,
        skin: 'line'
    });
    Table.on('row(currentTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    Table.on('tool(currentTableFilter)', function (obj) {
        var data = obj.data;
        if (obj.event === 'add') {
            client = obj.data.ClientID;
            parent.$("#UserID").val(obj.data.UserID);
            parent.$("#UserName").val(obj.data.UserName);
            var index = parent.layer.getFrameIndex(window.name);
            parent.layer.close(index);
        }
    });

    // 监听搜索操作
    form.on('submit(SelectControlSearch)', function (data) {

        //执行搜索重载
        Table.reload('currentTableId', {
            page: {
                curr: 1
            }
            , where: {
                UserName: $("#UserName").val()
            }
        }, 'data');
        return false;
    });
});