var columns;
var DictTree;
var Role;
var DeptList2;
layui.use(['jquery', 'form', 'table', 'layer', 'dtree', 'xmSelect', 'RequestTool', 'LayerTool'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    var Rootid;
    var whereData = {
        PlanName: $("#PlanName").val()
    };
    Table.render({
        elem: '#PlanTable',
        url: '/TestPlan/GetPlanData',
        toolbar: '#toolbar',
        cellMinWidth: 100,//最小宽度
        where: {
            ActName: $('#DictName').val(),
        },
        contentType: 'application/json',
        method: 'post',
        dataType: 'json',
        limit: 10,
        page: true,
        even: true,
        skin: 'nob',// 无边框风格
        size: 'lg',// 大尺寸
        defaultToolbar: ['', ''],
        cols: [[
            { field: "ID", title: "序号", hide: "true" },
            { title: '名称', field: 'Name', align: 'center' },
            { title: '编码', field: 'Code', align: 'center' },
            { title: '说明', field: 'Remark', align: 'center' },
            { title: '状态', field: 'State', align: 'center', templet: function (d) { return StateNoFormatter(d.State) } },
            { title: '操作', fixed: 'right', toolbar: '#tool' }
        ]],
    });

    Table.on('row(PlanTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    //操作列
    Table.on('tool(PlanTableFilter)', function (obj) { // 双击 toolDouble
        var data = obj.data; // 获得当前行数据
        var id = data.ID;

        // console.log(obj)
        const ev = obj.event;
        switch (true) {
            case ev == "edit":
                var index = layer.open({
                    title: false,
                    skin: 'layui-layer-molv', //样式类名
                    type: 2,
                    shade: 0.2,
                    offset: 'r',
                    anim: 'slideLeft', // 从右往左
                    maxmin: false,
                    shadeClose: false,
                    closeBtn: 0,
                    area: ['90%', '100%'],
                    content: '/TestPlan/Form?Key=' + id,
                });
                return false;
                break;
            case ev == "del":
                if (id == 0) {
                    layer.alert('请选中一行数据进行删除', {
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                layer.confirm('确定要测试计划-' + data.Name + '-吗?', { skin: 'layui-layer-molv' }, function (index) {
                    var addCallBack = function (data) {
                        if (data.Succeed) {
                            layer.alert("成功!", {
                                skin: 'layui-layer-molv' //样式类名
                                , closeBtn: 0
                            });
                            $('button[lay-filter="SettingSearch"]').click();//按钮刷新
                            layer.closeAll();
                        }
                        else {
                            return false;
                        }

                        //解除禁用
                    }
                    RequestTool.PostRequest('/TestPlan/Dels?Key=' + id, {}, addCallBack, "abc");
                });

                return false;
                break;
            case ev == "Auth":
                if (id == 0) {
                    layer.alert('请选中一行进行分配用户', {
                        title: "提示",
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }

                //分配按钮
                var index = layer.open({
                    title: data.Name + '-分配用户',
                    type: 2,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['80%', '80%'],
                    content: '/TestPlan/AllotPlanUser?Key=' + id,
                });
                return false;
                break;
            case ev == "Look":
                var index = layer.open({
                    title: false,
                    skin: 'layui-layer-molv', //样式类名
                    type: 2,
                    shade: 0.2,
                    offset: 'r',
                    anim: 'slideLeft', // 从右往左
                    maxmin: false,
                    shadeClose: false,
                    closeBtn: 0,
                    area: ['70%', '100%'],
                    content: '/TestPlan/Look?Key=' + id,
                });
                break;
                return false;
        }
        return false;
    });

    //工具栏
    Table.on('toolbar(PlanTableFilter)', function (obj) {
        var data = Table.checkStatus('PlanTable')
        var id = data.data.length > 0 ? data.data[0].ID : 0;
        const ev = obj.event;
        switch (true) {
            case ev == "add":

                // 重置清空
                $("#RuleInfo")[0].reset();
                layui.form.render();
                Rootid = "0";//主节点ID
                var index = layer.open({
                    title: '新增计划',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['20%', '60%'],
                    content: $('#RuleForm'),
                });

                return false;
                break;
            case ev == "TABLE_SEARCH":
                var _that = $("#searchField");
                if (_that.hasClass("layui-hide")) {
                    _that.removeClass('layui-hide');
                } else {
                    _that.addClass('layui-hide');
                }
                break;
        }
    });

    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {

        //执行搜索重载
        Table.reload('PlanTable', {
            page: {
                curr: 1
            }
            , where: {
                RoleName: data.field.RoleName,
                RoleState: data.field.RoleState
            }
        }, 'data');
        return false;
    });

    //监听提交
    form.on('submit(ItemSub)', function (data) {
        let postdata = {
            Name: data.field.Name,
            Code: data.field.Code,
            Remark: data.field.Remark,
            State: $('input[name="State"]:checked').val(),
            ID: Rootid
        };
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
        RequestTool.PostRequest('/TestPlan/SavePlan', JSON.stringify(postdata), addCallBack, "submit");
        return false;
    });
});