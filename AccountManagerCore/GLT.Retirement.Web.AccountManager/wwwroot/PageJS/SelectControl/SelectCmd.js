layui.use(['jquery', 'form', 'table', 'layer'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table;

    //ID = user.ID,
    //    Name = user.Name,
    //    ActName = user.ActName,
    //    CheckBit = user.CheckBit,
    //    CheckValue = user.CheckValue,
    Table.render({
        elem: '#currentTableId',
        url: '/SelectControl/GetOtherCmd',
        defaultToolbar: ['', ''],
        cellMinWidth: 100,//最小宽度
        contentType: 'application/json',
        method: 'post',
        dataType: 'json',
        cols: [[
            { field: 'button', title: '操作', toolbar: "#bar" },
            { field: "ID", title: "序号", hide: "true" },
            { title: '名称', field: 'CmdName', align: 'center' },
            { title: '指令内容', field: 'ActName', align: 'center' },
            { title: '指令内容', field: 'CommandType', align: 'center', templet: function (d) { return CommandFormatter(d.CommandType) } },
            //{ title: '校验位', field: 'CheckBit', align: 'center' },
            //{ title: '校验值', field: 'CheckValue', align: 'center' },
        ]],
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
            parent.$("#CmdData").val(JSON.stringify(obj.data));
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