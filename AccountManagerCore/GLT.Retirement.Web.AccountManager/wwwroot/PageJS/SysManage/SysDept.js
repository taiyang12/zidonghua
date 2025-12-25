var DeptList;
layui.use(['jquery', 'form', 'table', 'layer', 'treetable', 'xmSelect'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        treeTable = layui.treetable,
        xmSelect = layui.xmSelect;
    //iconPickerFa = layui.iconPickerFa;
    var whereData = {
        UserName: $("#UserNameChaXun").val()
    };
    layer.load(2);  //加载层
    var timestamp = new Date().getTime();
    var TableTree = treeTable.render({
        treeColIndex: 1,
        treeSpid: -1,
        treeIdName: 'DeptID',
        treePidName: 'DeptParentID',
        elem: '#DeptTable',
        url: '/SysManager/GetTreeDept?timestamp=' + timestamp,
        page: false,
        defaultToolbar: ['', ''],
        method: 'post',
        toolbar: '#toolbar',
        cols: [[
            //{ type: 'numbers' },
            //{ type: "radio", width: 50 },
            { field: 'DeptCode', title: '部门编码' },
            { field: 'DeptName', title: '部门名称' },
            { field: 'DeptTitle', title: '上级部门' },
            { field: 'DeptRemark', align: 'center', title: '部门描述' },
            { field: 'DeptHost', align: 'center', title: '部门位置' },
            { title: '操作', fixed: 'right', toolbar: '#tool' }

            //{ field: 'orderNumber', width: 60, align: 'center', title: '排序号' },
            //{ DeptHost: '#auth-state', align: 'center', title: '操作' }
        ]],
        even: true,
        done: function () {
            layer.closeAll('loading');
        }
    });

    Table.on('row(DeptTableFilter)', function (obj) {
        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');
        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    //iconPickerFa.render({
    //    // 选择器，推荐使用input
    //    elem: '#iconPicker',
    //    // 数据类型：fontClass/unicode，推荐使用fontClass
    //    // fa 图标接口
    //    url: "/lib/font-awesome-4.7.0/less/variables.less",
    //    // 是否开启搜索：true/false，默认true
    //    search: true,
    //    // 是否开启分页：true/false，默认true
    //    page: true,
    //    // 每页显示数量，默认12
    //    limit: 12,
    //    // 每个图标格子的宽度：'43px'或'20%'
    //    cellWidth: '43px',
    //    // 点击回调
    //    click: function (data) {
    //        //console.log(data);
    //        $("#DeptIcon").val("fa " + data.icon);
    //    },
    //    // 渲染成功后的回调
    //    success: function (d) {
    //        //console.log(d);
    //    }
    //});
    //下拉树
    DeptList = xmSelect.render({
        el: '#DeptList',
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
    GetDeptList();
    //监听工具条
    Table.on('tool(DeptTableFilter)', function (obj) {
        var data = obj.data; // 获得当前行数据
        var id = data.DeptID;
        // console.log(obj)
        const ev = obj.event;
        switch (true) {
            case ev == "del":
                // eg2
                layer.confirm('确定要删除吗?', { skin: 'layui-layer-molv' }, function (index) {
                    // do something
                    // …
                    layer.close(index);
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteDept?DeptID=' + id,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: id,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(layer.index);
                                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                            } else {
                                layer.msg('删除失败:原因是:' + data.msg);
                            }
                        },
                        error: function () {
                            layer.msg('失败');
                        }
                    });
                });
                break;
            case ev == "edit":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                var index = layer.open({
                    title: '编辑',
                    type: 1,
                    shade: 0.2,
                    skin: 'layui-layer-molv', //样式类名
                    maxmin: true,
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#DeptForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        $('#DeptName').val(data.DeptName);
                        $('#DeptCode').val(data.DeptCode);
                        DeptList.setValue([{ name: data.DeptTitle, value: data.DeptParentID }]);
                        $('#DeptRemark').val(data.DeptRemark);
                        $('#DeptHost').val(data.DeptHost);
                        Rootid = data.DeptID;
                        form.render();  //重新渲染表单
                    },
                    btn: ["确认", "关闭"],
                    btn1() {
                        Submit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });
                $(window).on("resize", function () {
                    layer.full(index);
                });
                return false;
                break;
        }
    });
    //监听工具条
    Table.on('toolbar(DeptTableFilter)', function (obj) {
        var data = Table.checkStatus('DeptTable');
        console.log(data);
        var id = data.data.length > 0 ? data.data[0].DeptID : 0;;
        const ev = obj.event;
        switch (true) {
            case ev == "add":
                // 重置清空
                Rootid = "0";//主节点ID
                var index = layer.open({
                    title: '新增菜单',
                    type: 1,
                    shade: 0.2,
                    skin: 'layui-layer-molv', //样式类名
                    maxmin: true, 
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#DeptForm'),  
                    btn: ["确认", "关闭"],
                    btn1() {
                        Submit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });
                document.getElementById('DeptName').value = null;
                document.getElementById('DeptCode').value = null;
                //document.getElementById('DeptTitle').value = null;
                document.getElementById('DeptRemark').value = null;
                document.getElementById('DeptHost').value = null;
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
            case ev == "del":
                if (data.data.length <= 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                // eg2
                layer.confirm('确定要删除吗?', { skin: 'layui-layer-molv' }, function (index) {
                    // do something
                    // …
                    layer.close(index);
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteDept?DeptID=' + id,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: id,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(layer.index);
                                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                            } else {
                                layer.msg('删除失败:原因是:' + data.msg);
                            }
                        },
                        error: function () {
                            layer.msg('失败');
                        }
                    });
                });
                break;
            case ev == "edit":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                console.log(445)
                var index = layer.open({
                    title: '编辑',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#DeptForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        $('#DeptName').val(data.data[0].DeptName);
                        $('#DeptCode').val(data.data[0].DeptCode);
                        DeptList.setValue([{ name: data.data[0].DeptTitle == null ? "" : data.data[0].DeptTitle, value: data.data[0].DeptParentID }]);
                        $('#DeptRemark').val(data.data[0].DeptRemark);
                        $('#DeptHost').val(data.data[0].DeptHost);
                        Rootid = data.data[0].DeptID;
                        form.render();  //重新渲染表单
                    },
                    btn: ["确认", "关闭"],
                    btn1() {
                        Submit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });
                $(window).on("resize", function () {
                    layer.full(index);
                });
                return false;
                break;
        }
    });

    // 定义弹出框函数
    function showMessage(message) {
        layui.layer.confirm(message, {
            skin: 'layui-layer-molv', // 使用墨绿主题
            title: '信息',
            btn: ['确定'] // 只显示一个按钮
        }, function (index) {
            // 这里是点击确认后的回调函数，你可以在这里写点击确认后需要执行的代码
            layer.close(index);
        });
    }
    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {
        //TableTree();
    });
    function Submit() {
        //监听提交
        form.submit('Item', function (data) {
            var Parent = DeptList.getValue();
            let postdata = {
                DeptName: data.field.DeptName,
                DeptCode: data.field.DeptCode,
                DeptRemark: data.field.DeptRemark,
                DeptHost: data.field.DeptHost,
                DeptParentID: Parent.length > 0 ? Parent[0].value : -1,
                DeptTitle: Parent.length > 0 ? Parent[0].name : "",
                DeptID: Rootid
            };
            if (postdata.DeptParentID == postdata.DeptID) {
                showMessage('上级部门不能选择自己');
                return;
            }
            //编号姓名不能重复
            for (var i = 0; i < Table.cache.DeptTable.length; i++) {
                if (postdata.DeptCode == Table.cache.DeptTable[i].DeptCode && postdata.DeptID != Table.cache.DeptTable[i].DeptID) {
                    showMessage('编号已存在');
                    return;
                }
                if (postdata.DeptName == Table.cache.DeptTable[i].DeptName && postdata.DeptID != Table.cache.DeptTable[i].DeptID) {
                    showMessage('部门已存在');
                    return;
                }

            }
            $.ajax({
                type: 'POST',
                url: '/SysManager/InsertDept',
                contentType: 'application/json',
                dataType: 'json',
                data: JSON.stringify(postdata),
                success: function (data) {
                    if (data.Succeed) {
                        layer.msg('成功');
                        layer.close(layer.index);
                        $('button[lay-filter="data-search-btn"]').click();//按钮刷新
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
});


//获取下拉框的数据
function GetDeptList() {
    $.ajaxSettings.async = false;
    $.post("/SysManager/GetDeptList", function (msg) {
        DeptList.update({
            data: msg.data,
            autoRow: true,
        })
    });
};
///清楚图标
//function clearIcon() {
//    layui.use(['iconPickerFa'], function () {
//        layui.iconPickerFa.checkIcon('iconPicker', "");
//        $("#F_Icon").val("");
//    });
//}