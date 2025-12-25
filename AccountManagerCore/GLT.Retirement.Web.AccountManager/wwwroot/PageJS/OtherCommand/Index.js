var StartTime;
var EndTime;
layui.use(['jquery', 'form', 'table', 'layer', 'laydate', 'soulTable', 'xmSelect', 'RequestTool', 'LayerTool'], function () {
    var $ = layui.jquery,
        form = layui.form,
        Table = layui.table,
        layer = layui.layer,
        laydate = layui.laydate,
        soulTable = layui.soulTable,
        xmSelect = layui.xmSelect,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    Table.render({
        elem: '#OtherCmdTable',
        url: '/OtherCommand/GetOtherMac',
        where: {
            UserName: $("#UserName").val()
        },
        contentType: 'application/json',
        method: 'post',
        dataType: 'json',
        limits: [10, 15, 20, 25, 50, 100],
        page: true,
        height: 'full-160',
        defaultToolbar: ['', ''],
        method: 'post',
        toolbar: '#toolbar',
        even: true,
        cols: [[
            {
                title: '', width: 80, collapse: true, children: function (row) {
                    return [
                        {
                            title: '命令信息'
                            , url: '/OtherCommand/GetOtherCmd'
                            , height: 300
                            , limit: 20
                            , defaultToolbar: ['', '']
                            , method: 'post'
                            , toolbar: '<div><a class="layui-btn layui-btn-sm layui-btn-radius" lay-event="reload"><i class="layui-icon layui-icon-refresh"></i>重载</a><a class="layui-btn layui-btn-normal layui-btn-sm layui-btn-radius" lay-event="addanimal"><i class="layui-icon layui-icon-add-1"></i>添加命令</a><a class="layui-btn layui-btn-sm layui-btn-warm layui-btn-radius" lay-event="close"><i class="layui-icon layui-icon-logout"></i>关闭</a></div>'
                            , where: function (row) {
                                var params = {
                                    Machine: row.ID
                                }
                                return params
                            }
                            , cols: [[
                                {
                                    title: '操作', fixed: 'left', templet: function (row) {
                                        return '<a class="layui-btn layui-btn-xs layui-btn-radius" lay-event="childEdit">编辑</a><a class="layui-btn layui-btn-warm layui-btn-xs layui-btn-radius" lay-event="childDel">删除</a>'
                                    }
                                },
                                { field: 'Name', title: '指令名称', fixed: 'left' },
                                { field: 'ActName', title: '指令内容', fixed: 'left' },
                                { field: 'CheckValue', title: '返回内容', fixed: 'left' },
                                { field: 'ID', title: '', hide: true },
                            ]]
                            , toolEvent: function (obj, pobj) {

                                // obj 子表当前行对象
                                // pobj 父表当前行对象
                                var childId = this.id; // 通过 this 对象获取当前子表的id
                                const ev = obj.event;
                                switch (true) {
                                    case ev == "childEdit":
                                        var index = layer.open({
                                            title: '修改型号',
                                            type: 1,
                                            shade: 0.2,
                                            maxmin: true,
                                            shadeClose: false,
                                            skin: 'layui-layer-molv', //样式类名
                                            area: ['20%', '60%'],
                                            content: $('#RoleForm'),
                                            btn: ["确认", "关闭"],
                                            success: function (layero, index) {

                                                //$('#SeriesNo').val(obj.data.SeriesNo);
                                                $('#Name').val(obj.data.Name);
                                                $('#ActName').val(obj.data.ActName);
                                                $('#CheckValue').val(obj.data.CheckValue);
                                            },
                                            btn1() {
                                                var addCallBack = function (data) {
                                                    if (data.Succeed) {
                                                        close();
                                                    }
                                                    else {
                                                        LayerTool.ShowSuccessMessage(data.msg, false, null);
                                                        return false;
                                                    }
                                                }
                                                var para = {
                                                    ID: obj.data.ID,
                                                    MachineID: pobj.data.ID,
                                                    Name: $("#Name").val(),
                                                    ActName: $("#ActName").val(),
                                                    CheckValue: $("#CheckValue").val()
                                                };
                                                RequestTool.PostRequest('/OtherCommand/SaveOtherCommand', JSON.stringify(para), addCallBack, "submit");
                                            },
                                            btn2() {
                                                layer.closeAll();
                                            }
                                        });
                                        return false;
                                        break
                                    case ev == "childDel":
                                        layer.confirm('确定要删除-' + obj.data.Name + '-吗?', {
                                            skin: 'layui-layer-molv'
                                        }, function (index) {
                                            var addCallBack = function (data) {
                                                if (data.Succeed) {
                                                    close();
                                                }
                                                else {
                                                    LayerTool.ShowSuccessMessage(data.msg, false, null);
                                                    return false;
                                                }
                                            }

                                            RequestTool.PostRequest('/OtherCommand/DelOtherCommand?Key=' + obj.data.ID, {}, addCallBack, "submit");
                                        });
                                        return false;
                                        break;
                                }
                            }
                            , toolbarEvent: function (obj, pobj) {

                                // obj 子表当前行对象
                                // pobj 父表当前行对象
                                if (obj.event === 'reload') {
                                    Table.reload(this.id)
                                    layer.msg('重载成功！')
                                } else if (obj.event === 'addanimal') {
                                    var index = layer.open({
                                        title: '新增指令',
                                        type: 1,
                                        shade: 0.2,
                                        maxmin: true,
                                        shadeClose: false,
                                        skin: 'layui-layer-molv', //样式类名
                                        area: ['20%', '60%'],
                                        content: $('#RoleForm'),
                                        btn: ["确认", "关闭"],
                                        btn1() {
                                            var addCallBack = function (data) {
                                                if (data.Succeed) {
                                                    close();
                                                }
                                                else {
                                                    LayerTool.ShowSuccessMessage(data.msg, false, null);
                                                    return false;
                                                }
                                            }
                                            var para = {
                                                ID: 0,
                                                MachineID: pobj.data.ID,
                                                Name: $("#Name").val(),
                                                ActName: $("#ActName").val(),
                                                CheckValue: $("#CheckValue").val()
                                            };
                                            RequestTool.PostRequest('/OtherCommand/SaveOtherCommand', JSON.stringify(para), addCallBack, "submit");
                                        },
                                        btn2() {
                                            layer.closeAll();
                                        }
                                    });
                                } else if (obj.event === 'close') {
                                    pobj.close()
                                } else if (pobj.event == 'Add') {
                                }
                            }

                            , done: function () {
                                soulTable.render(this);
                            }
                        }]
                }
            },
            { field: 'Name', title: '名称', sort: true },
            { field: 'MachinePort', title: '波特率', sort: true },
            { field: 'State', title: '状态', templet: function (d) { return StateNoFormatter(d.State) } },
            { field: 'ID', title: '序号', hide: "true" },
            { title: '操作', fixed: 'right', toolbar: '#tool' }

        ]], done: function () {
            soulTable.render(this)
        }
    });
    Table.on('row(OtherCmdTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    //工具栏
    Table.on('toolbar(OtherCmdTableFilter)', function (obj) {
        var data = Table.checkStatus('OtherCmdTable')
        var id = data.data.length > 0 ? data.data[0].ClientID : null;
        const ev = obj.event;
        switch (true) {
            case ev == "add":
                var index = layer.open({
                    title: '新增机器',
                    skin: 'layui-layer-molv', //样式类名
                    type: 2,
                    shade: 0.2,
                    maxmin: false,
                    shadeClose: false,
                    area: ['25%', '70%'],// 宽 高
                    content: '/OtherCommand/AddMachine',
                });
                return false;
                break;
        }
    });

    //操作列
    Table.on('tool(OtherCmdTableFilter)', function (obj) { // 双击 toolDouble
        var data = obj.data; // 获得当前行数据
        var id = data.ID;

        // console.log(obj)
        const ev = obj.event;
        switch (true) {
            case ev == "del":
                if (id == 0) {
                    layer.alert('请选中一行数据进行删除', {
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                layer.confirm('确定要删除-' + data.Name + '-吗?', {
                    skin: 'layui-layer-molv'
                }, function (index) {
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

                    RequestTool.PostRequest('/OtherCommand/DelMachine?Key=' + id, {}, addCallBack, "submit");
                });

                return false;
                break;
            case ev == "edit":
                if (id == 0) {
                    layer.alert('请选中一进行修改', {
                        title: "提示",
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                var index = layer.open({
                    title: '编辑-' + data.Name + '-账号',
                    type: 2,
                    shade: 0.2,
                    maxmin: false,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['25%', '70%'],// 宽 高
                    content: '/OtherCommand/AddMachine?Machine=' + id,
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
        Table.reload('OtherCmdTable', {
            page: {
                curr: 1
            }
            , where: {
                UserName: $("#UserName").val()
            }
        }, 'data');
        return false;
    });

    form.on('submit(Import)', function (data) {
        var index = layer.open({
            title: '批量导入',
            type: 2,
            shade: 0.2,
            maxmin: false,
            skin: 'layui-layer-molv', //样式类名
            shadeClose: false,
            area: ['70%', '80%'],
            content: '/ImpExp/Index?TypeCode=2',
        });
        return false;
    });

    function close() {
        layer.close(layer.index);
        layer.msg('成功', { icon: 1 });

        $('button[lay-filter="data-search-btn"]').click();//按钮刷新
    }
});

function RiQI(obj) {
    var fulLYEAR = obj.year;
    var Month = obj.month;
    var Day = obj.date;

    return fulLYEAR + "-" + Month + "-" + Day;
}