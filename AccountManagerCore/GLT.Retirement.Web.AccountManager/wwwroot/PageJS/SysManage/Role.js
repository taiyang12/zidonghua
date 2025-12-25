var columns;
var DictTree;
var Role;
var DeptList2;
layui.use(['jquery', 'form', 'table', 'layer', 'dtree', 'xmSelect'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        dtree = layui.dtree,
        xmSelect = layui.xmSelect;

    //GetText();
    var Rootid;
    var whereData = {
        RoleName: $("#RoleName").val()
    };

    Table.render({
        elem: '#RoleTable',
        url: '/SysManager/GetRoleDataGrid',
        toolbar: '#toolbar',
        cellMinWidth: 100,//最小宽度
        where: {
            jObject: JSON.stringify(whereData)
        },
        method: 'post',
        defaultToolbar: ['exports', 'print'],
        cols: [[
            { field: "id", title: "序号", hide: "true" },
            { title: '角色名称', field: 'RoleName', align: 'center' },
            { title: '角色编码', field: 'RoleCode', align: 'center' },
            { title: '角色说明', field: 'RoleRemark', align: 'center' },
            { title: '角色状态', field: 'RoleState', align: 'center', templet: function (d) { return StateNoFormatter(d.RoleState) } },
            { title: '测试动作', field: 'RoleScope', align: 'center', templet: function (d) { return RoleScopeFormatter(d.RoleScope) } },
            { title: '操作', fixed: 'right', toolbar: '#tool' }
        ]],
        limits: [10, 15, 20, 25, 50, 100],
        limit: 10,
        page: true,
        even: true,
        skin: 'nob',// 无边框风格
        size: 'lg',// 大尺寸
        done: function () {
            $('body').on("mouseenter", ".layui-table-body tr", function () {
                $(this).siblings().find("div").css("color", "#666");
                $(this).find("div").css("color", "#4DA1FF");
            });
        }
    });

    //下拉树
    DeptList2 = xmSelect.render({
        el: '#UserDeptID',
        radio: true,
        model: { label: { type: 'text' } },
        clickClose: true,
        tree: {

            //是否显示树状结构
            show: false,

            //是否展示三角图标
            showFolderIcon: true,

            //是否显示虚线
            showLine: true,

            //间距
            indent: 20,

            //默认展开节点的数组, 为 true 时, 展开所有节点
            expandedKeys: [],

            //是否严格遵守父子模式
            strict: false,

            //是否开启极简模式
            simple: false,

            //点击节点是否展开
            clickExpand: true,

            //点击节点是否选中
            clickCheck: true,
        },
        height: '150px',
        data: []
    });

    //需要写在声明之后
    GetDeptList2();
    Table.on('row(RoleTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    //操作列
    Table.on('tool(RoleTableFilter)', function (obj) { // 双击 toolDouble
        var data = obj.data; // 获得当前行数据
        var id = data.ID;

        // console.log(obj)
        const ev = obj.event;
        switch (true) {
            case ev == "Del":
                if (id == 0) {
                    layer.alert('请选中一行数据进行删除', {
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                layer.confirm('确定要删除角色-' + data.RoleName + '-吗?', function (index) {

                    // do something
                    // …
                    layer.close(index);
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteRole?id=' + id,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: id,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(layer.index);
                                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                                layer.msg('成功');
                            } else {
                                layer.alert('删除失败:原因是:' + data.msg, {
                                    skin: 'layui-layer-molv' //样式类名
                                    , closeBtn: 0
                                });
                            }
                        },
                        error: function () {
                            layer.msg('失败');
                        }
                    });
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
                    title: '编辑-' + data.RoleName + '-账号',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['20%', '60%'],
                    content: $('#RoleForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        $('#RoleName').val(data.RoleName);
                        $('#RoleCode').val(data.RoleCode);
                        $('#RoleRemark').val(data.RoleRemark);
                        $("input[name=RoleState][value=1]").attr("checked", data.RoleState == 1 ? true : false);
                        $("input[name=RoleState][value=0]").attr("checked", data.RoleState == 0 ? true : false);
                        $("input[name=RoleScope][value=1]").attr("checked", data.RoleScope == 1 ? true : false);
                        $("input[name=RoleScope][value=0]").attr("checked", data.RoleScope == 0 ? true : false);
                        Rootid = data.ID;
                        form.render();  //重新渲染表单
                    },
                });
                return false;
                break;
            case ev == "Auth":
                if (id == 0) {
                    layer.alert('请选中一行进行权限分配', {
                        title: "提示",
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                Rootid = id;
                var index = layer.open({
                    title: data.RoleName + '-分配权限',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['60%', '60%'],
                    content: $('#ItemForm'),
                    btn: ['分配', '关闭'],
                    btn1: function (index, layero, that) {
                        var params = dtree.getCheckbarNodesParam(DictTree);

                        var params = dtree.getCheckbarNodesParam(DictTree);

                        let postdata = {
                            Menubutton: params,
                            ID: Rootid
                        };
                        $.ajax({
                            type: 'POST',
                            url: '/SysManager/AllotMenubutton',
                            contentType: 'application/json',
                            dataType: 'json',
                            data: JSON.stringify(postdata),
                            success: function (data) {
                                if (data.Succeed) {
                                    layer.closeAll();
                                    $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                                    layer.msg('成功');
                                } else {
                                    layer.alert(data.msg, {
                                        skin: 'layui-layer-molv' //样式类名
                                        , closeBtn: 0
                                    });
                                }
                            },
                            error: function () {
                                layer.msg('失败');
                            }
                        });
                    },
                    btn2: function (index, layero, that) {
                        layer.closeAll();
                    },
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显

                        ///开始获取对应角色的权限菜单
                        // 初始化树
                        DictTree = dtree.render({
                            elem: "#DictTree",
                            height: 'full-15',
                            width: '260px',
                            method: "POST",
                            async: false,
                            line: true,  // 显示树线
                            icon: ["0", "-1"],  // 显示非最后一级节点图标，隐藏最后一级节点图标
                            initLevel: 1,
                            record: true,
                            url: "/SysManager/GetModelData", // 使用url加载（可与data加载同时存在）
                            checkbar: true,
                            checkbarType: "no-all",
                            checkbarData: "halfChoose",
                            done: function (res, $ul, first) {
                                if (first) {
                                    $.ajax({
                                        url: '/SysManager/GetRoleModelData?ID=' + Rootid,
                                        type: "post",
                                        async: false,
                                        success: function (resut) {
                                            var esut = resut;

                                            // 多级复选框
                                            var params = dtree.chooseDataInit("DictTree", resut.data);
                                        }
                                    });
                                }
                            }
                        });
                        form.render();  //重新渲染表单
                    },
                });
                return false;
                break;
            case ev == "AuthUser":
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
                    title: data.RoleName + '-分配用户',
                    type: 2,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['80%', '80%'],
                    content: '/SysManager/AllotRoleUser?Role=' + id,
                });
                return false;
                break;
            case ev == 'Look':

                //查看当前角色下有哪些用户展示表格 还可以删除
                //弹出一个框框 里面一个表格 根据角色ID查询用户
                if (id == 0) {
                    layer.alert('请选中一行进行权限分配', {
                        title: "提示",
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                Role = id;
                var index = layer.open({
                    title: '查看已分配用户',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['80%', '80%'],
                    content: $('#UserForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显

                        ///查看已分配角色的用户
                        Table.render({
                            elem: '#RoleUserTable',
                            url: '/SysManager/GetRoleUserDataGrid?RoleID=' + Role,
                            cellMinWidth: 100,//最小宽度
                            method: 'post',
                            defaultToolbar: ['exports', 'print'],
                            cols: [[
                                { field: "UserID", title: "序号", hide: "true" },
                                { title: '用户名', field: 'UserCode', align: 'center' },
                                { title: '姓名', field: 'UserName', align: 'center' },
                                { title: '性别', field: 'UserGender', align: 'center', templet: function (d) { return sexIntFormatter(d.UserSex) } },
                                { title: '手机号', field: 'UserMobile', align: 'center' },
                                { title: '身份证', field: 'UserIDCard', align: 'center' },
                                { title: '地址', field: 'UserAddress', align: 'center' },
                                { title: '邮箱', field: 'UserMail', align: 'center' },
                                {
                                    title: '部门',
                                    field: 'UserDeptID',
                                    align: 'center',
                                    templet: function (d) {
                                        var DeptTitle = null;
                                        for (var i = 0; i < DeptList2.options.data.length; i++) {
                                            if (d.UserDeptID == '0') {
                                                DeptTitle = "依电科技";
                                                break;
                                            }
                                            if (DeptList2.options.data[i].value === d.UserDeptID.toString()) {
                                                DeptTitle = DeptList2.options.data[i].name;
                                                break;
                                            }
                                        }
                                        return DeptTitle || '';
                                    }
                                },
                                { title: '状态', field: 'UserState', align: 'center', templet: function (d) { return StateNoFormatter(d.UserState) } }
                            ]],
                            limits: [10, 15, 20, 25, 50, 100],
                            limit: 10,
                            page: true,
                            even: true,
                            skin: 'nob',// 无边框风格
                            size: 'lg',// 大尺寸
                            done: function () {
                                $('body').on("mouseenter", ".layui-table-body tr", function () {
                                    $(this).siblings().find("div").css("color", "#666");
                                    $(this).find("div").css("color", "#4DA1FF");
                                });
                            }
                        });
                        form.render();  //重新渲染表单
                    }
                });
                return false;
                break;
            case ev == 'AuthMachine':
                if (id == 0) {
                    layer.alert('请选中一行进行权限分配', {
                        title: "提示",
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                Rootid = id;
                var index = layer.open({
                    title: data.RoleName + '-分配权限',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['60%', '60%'],
                    content: $('#MachineForm'),
                    btn: ['分配', '关闭'],
                    btn1: function (index, layero, that) {
                        var params = dtree.getCheckbarNodesParam(DictTree);
                        let postdata = {
                            Menubutton: params,
                            ID: Rootid
                        };
                        $.ajax({
                            type: 'POST',
                            url: '/TestCommand/AllotMenubutton',
                            contentType: 'application/json',
                            dataType: 'json',
                            data: JSON.stringify(postdata),
                            success: function (data) {
                                if (data.Succeed) {
                                    layer.closeAll();
                                    $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                                    layer.msg('成功');
                                } else {
                                    layer.alert(data.msg, {
                                        skin: 'layui-layer-molv' //样式类名
                                        , closeBtn: 0
                                    });
                                }
                            },
                            error: function () {
                                layer.msg('失败');
                            }
                        });
                    },
                    btn2: function (index, layero, that) {
                        layer.closeAll();
                    },
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显

                        ///开始获取对应角色的权限菜单
                        // 初始化树
                        DictTree = dtree.render({
                            elem: "#MachineTree",
                            height: 'full-15',
                            width: '260px',
                            method: "POST",
                            async: false,
                            line: true,  // 显示树线
                            icon: ["0", "-1"],  // 显示非最后一级节点图标，隐藏最后一级节点图标
                            initLevel: 1,
                            record: true,
                            url: "/TestMachine/GetCommandsData", // 使用url加载（可与data加载同时存在）
                            checkbar: true,
                            checkbarType: "no-all",
                            checkbarData: "halfChoose",
                            done: function (res, $ul, first) {
                                if (first) {
                                    $.ajax({
                                        url: '/TestCommand/GetRoleModelData?ID=' + Rootid,
                                        type: "post",
                                        async: false,
                                        success: function (resut) {
                                            var esut = resut;

                                            // 多级复选框
                                            var params = dtree.chooseDataInit("MachineTree", resut.data);
                                        }
                                    });
                                }
                            }
                        });
                        form.render();  //重新渲染表单
                    },
                });
                return false;
                break;
        }
    });

    //工具栏
    Table.on('toolbar(RoleTableFilter)', function (obj) {
        var data = Table.checkStatus('RoleTable')
        var id = data.data.length > 0 ? data.data[0].ID : 0;
        const ev = obj.event;
        switch (true) {
            case ev == "add":

                // 重置清空
                $("#RoleInfo")[0].reset();
                layui.form.render();
                Rootid = "0";//主节点ID
                var index = layer.open({
                    title: '新增角色',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['20%', '60%'],
                    content: $('#RoleForm'),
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
        Table.reload('RoleTable', {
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
            RoleName: data.field.RoleName,
            RoleCode: data.field.RoleCode,
            RoleRemark: data.field.RoleRemark,
            RoleState: $('input[name="RoleState"]:checked').val(),
            RoleScope: $('input[name="RoleScope"]:checked').val(),
            ID: Rootid
        };
        $.ajax({
            type: 'POST',
            url: '/SysManager/InsertRole',
            contentType: 'application/json',
            dataType: 'json',
            data: JSON.stringify(postdata),
            success: function (data) {
                if (data.Succeed) {
                    layer.closeAll();
                    $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                    layer.msg('成功');
                } else {
                    layer.alert('保存失败:原因是:' + data.msg, {
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                }
            },
            error: function () {
                layer.msg('失败');
            }
        });
        return false;
    });
});
function GetDeptList2() {
    $.ajaxSettings.async = false;
    $.post("/SysManager/GetDeptList2", function (msg) {
        DeptList2.update({
            data: msg.data,
            autoRow: true,
        })
    });
    $.ajaxSettings.async = true;
};