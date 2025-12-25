var MenuList;
var TableTree;
layui.use(['jquery', 'form', 'table', 'layer', 'treetable', 'xmSelect', 'iconPickerFa'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        treeTable = layui.treetable,
        xmSelect = layui.xmSelect,
        iconPickerFa = layui.iconPickerFa;
    var whereData = {
        UserName: $("#txt_keyword").val()
    };
    // 渲染表格
    var renderTable = function () {
        layer.load(2);
        treeTable.render({
            treeColIndex: 1,
            treeSpid: -1,
            treeIdName: 'authorityId',
            treePidName: 'parentId',
            elem: '#MenuTable',
            url: '/SysManager/GetTreeMenu',
            page: false,
            defaultToolbar: ['', ''],
            method: 'post',
            toolbar: '#toolbar',
            cols: [[
                { type: 'numbers' },
                //{ type: "radio", width: 50 },
                { field: 'authorityName', title: '菜单名称' },
                { field: 'menuTitle', title: '上级菜单' },
                //{
                //    field: 'menuIcon', title: '图标', width: 60,
                //    templet: function (d) {
                //        return d.F_Icon == "" ? "<i class=\"fa \"></i>" : "<i class=\"fa " + d.menuIcon + "\"></i>";
                //    }
                //},
                { field: 'menuUrl', align: 'center', title: '路径' },
                { field: 'MenuState', align: 'center', title: '菜单状态', templet: function (d) { return StateNoFormatter(d.MenuState) } },
                { field: 'orderNumber', width: 60, align: 'center', title: '排序号' },
                { title: '操作', fixed: 'right', toolbar: '#tool' }
            ]],
            even: true,
            done: function () {
                layer.closeAll('loading');
            }
        });
    };
    renderTable();
    Table.on('row(MenuTableFilter)', function (obj) {
        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');
        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    //下拉树
    MenuList = xmSelect.render({
        el: '#MenuList',
        radio: true,
        model: { label: { type: 'text' } },
        clickClose: true,
        tree: {
            //是否显示树状结构
            show: true,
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
    GetMenuList();
    //监听工具列
    Table.on('tool(MenuTableFilter)', function (obj) { // 双击 toolDouble
        var data = obj.data; // 获得当前行数据
        var id = data.authorityId;
        // console.log(obj)
        const ev = obj.event;
        switch (true) {
            case ev == "edit":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                MenuList.setValue([])
                var index = layer.open({
                    title: '修改',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['40%', '60%'],
                    content: $('#MenuForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        form.val('Item', {
                            "MenuState": data.MenuState
                        });
                        $('#MenuName').val(data.authorityName);
                        $('#MenuLink').val(data.menuUrl);
                        MenuList.setValue([{ name: data.menuTitle, value: data.parentId }]);
                        $('#MenuSort').val(data.orderNumber);
                        //$("input[name=MenuState][value=1]").attr("checked", data.MenuState == 1 ? true : false);
                        //$("input[name=MenuState][value=0]").attr("checked", data.MenuState == 0 ? true : false);
                        Rootid = data.authorityId;
                        //if (data.menuIcon == '' || data.menuIcon == null) {
                        //    document.getElementById('icon').className = "fa fa-hand-pointer-o";
                        //}
                        //else {
                        //    document.getElementById('icon').className = data.menuIcon;
                        //}

                        form.render();  //重新渲染表单
                    },
                    btn: ["确认", "关闭"],
                    btn1() {
                        SubMit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });
                $(window).on("resize", function () {
                    layer.full(index);
                });
                return false;
            case ev == "Btn":
                if (id == 0) {
                    layer.alert('请选中一行数据', {
                        skin: 'layui-layer-molv' //样式类名
                        , closeBtn: 0
                    });
                    return;
                }
                if (data.menuUrl == null || data.menuUrl == '') {
                    layer.msg('选择的是目录,不能分配按钮,请选择菜单', { icon: 5 });
                    return;
                }
                //分配按钮 
                var index = layer.open({
                    title: data.authorityName + '-分配按钮',
                    type: 2,
                    shade: 0.2,
                    maxmin: true,
                    skin: 'layui-layer-molv', //样式类名
                    shadeClose: true,
                    area: ['80%', '81%'],
                    content: '/SysManager/AllotMenuBtn?Menu=' + id,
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
                layer.confirm('确定要删除吗?', { skin: 'layui-layer-molv' }, function (index) {
                    skin: 'layui-layer-molv', //样式类名
                        // do something
                        // …
                        layer.close(index);
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteMenu?Menu=' + id,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: id,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(layer.index);
                                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                                layer.msg('成功');
                                renderTable();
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
        }
    });
    //监听工具条
    Table.on('toolbar(MenuTableFilter)', function (obj) {
        var data = Table.checkStatus('MenuTable');
        console.log(data);
        var id = data.data.length > 0 ? data.data[0].authorityId : 0;;
        const ev = obj.event;
        switch (true) {
            case ev == "add":
                $("#MenuInfo")[0].reset();
                MenuList.setValue([])
                layui.form.render();
                Rootid = "0";//主节点ID
                var index = layer.open({
                    title: '新增菜单',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    skin: 'layui-layer-molv', //样式类名
                    area: ['40%', '60%'],
                    content: $('#MenuForm'),//SubMit()
                    btn: ["确认", "关闭"],
                    btn1() {
                        SubMit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });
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
        //TableTree();

        renderTable();
    });
    //监听提交
    function SubMit() {
        form.submit('MenuInfo', function (data) {
            var Parent = MenuList.getValue();
            let postdata = {
                MenuName: data.field.MenuName,
                MenuLink: data.field.MenuLink,
                MenuSort: data.field.MenuSort,
                MenuRemark: data.field.MenuRemark,
                MenuParentID: Parent.length > 0 ? Parent[0].value : -1,
                MenuTitle: Parent.length > 0 ? Parent[0].name : "",
                MenuState: $('input[name="MenuState"]:checked').val(),
                /*  MenuIcon: document.getElementById('icon').className,*/
                MenuID: Rootid
            };
            $.ajax({
                type: 'POST',
                url: '/SysManager/InsertMenu',
                contentType: 'application/json',
                dataType: 'json',
                data: JSON.stringify(postdata),
                success: function (data) {
                    if (data.Succeed) {
                        layer.closeAll();
                        renderTable(); // 刷新表格
                        $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                        layer.msg('成功');
                    } else {
                        layer.msg('保存失败:原因是:' + data.msg);
                    }
                },
                error: function () {
                    layer.msg('失败');
                }
            });
            return false;
        });
    }


    $("#icon").click(function () {
        openIconList();
    });
    $("#selIcon li").click(function () {
        $("#icon").attr("class", $(this).attr("class"));
        $("#Iconic").val($(this).attr("class"));
        alert($("#Iconic").val($(this).attr("class")));
        $("#selIcon").hide();
    });
});
function openIconList() {
    var index = layer.open({
        title: '新增菜单',
        type: 1,
        shade: 0.2,
        maxmin: true,
        shadeClose: false,
        skin: 'layui-layer-molv', //样式类名
        area: ['40%', '60%'],
        content: $('#modalwindowicon'),
    });
    //$('#modalwindowicon').window('open');
    //$('#modalwindowicon').parent("div").css("top", "50px");
    //$('#modalwindowicon').show();
}

function ButtonClose() {
    $("#buttonSelect").datagrid('reload');
    $('#button').dialog('close');
}

//获取下拉框的数据
function GetMenuList() {
    $.ajaxSettings.async = false;
    $.post("/SysManager/GetMenuList", function (msg) {
        MenuList.update({
            data: msg.data,
            autoRow: true,
        })
    });
};
/////清楚图标
//function clearIcon() {
//    layui.use(['iconPicker'], function () {
//        layui.iconPickerFa.checkIcon('iconPicker', "");
//        $("#MenuIcon").val("");
//    });
//}
function checkNumber(input) {
    input.value = input.value.replace(/[^0-9]/g, '');
}