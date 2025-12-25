var columns;
var index;
layui.use(['jquery', 'form', 'table', 'layer'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table;
    //GetText();
    var Rootid;
    var whereData = {
        ButtonName: $("#ButtonNameChaXun").val()
    };
    var timestamp = new Date().getTime();
    Table.render({
        elem: '#ButtonTable',
        url: '/SysManager/GetButtonsDataGrid?timestamp=' + timestamp,
        cellMinWidth: 100,//最小宽度
        where: {
            jObject: JSON.stringify(whereData)
        },
        method: 'post',
        toolbar: '#toolbar',
        defaultToolbar: ['exports', 'print'],
        cols: [[
            //{ type: "radio", width: 50 },
            { field: "id", title: "序号", hide: "true" },
            //{ title: '编号', field: 'ButtonCode', align: 'center' },
            { title: '名称', field: 'ButtonName', align: 'center' },
            { title: '事件', field: 'ButtonEvent', align: 'center' },
            { title: '按钮类型', field: 'ButtonType', align: 'center', templet: function (d) { return ButtonIntFormatter(d.ButtonType) } },
            { title: '备注', field: 'ButtonNotes', align: 'center' },
            { title: '状态', field: 'ButtonState', align: 'center', templet: function (d) { return UserStateIntFormatter(d.ButtonState) } },
            { title: '操作', fixed: 'right', toolbar: '#tool' }
        ]],
        limits: [10, 15, 20, 25, 50, 100],
        limit: 10,
        page: true,
        skin: 'line',
        even:true
    });
    Table.on('row(ButtonTableFilter)', function (obj) {
        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');
        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    Table.on('tool(ButtonTableFilter)', function (obj) {
        var data = obj.data; // 获得当前行数据
        var id = data.ID;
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
            case ev == "del":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                } layer.close(index);
                //$.ajax({
                //    type: 'POST',
                //    url: '/SysManager/DeleteStart?id=' + id,
                //    contentType: 'application/json',
                //    dataType: 'json',
                //    data: id,
                //    success: function (data) {
                //        if (data.Succeed) {
                //            layer.msg('按钮已和菜单关联');
                //            return;
                //        } else {
                //        }
                //    },
                //    error: function () {
                //        layer.msg('失败');
                //    }
                //});
                // eg2
                layer.confirm('确定要删除吗?',  { skin: 'layui-layer-molv' }, function (index) {
                    // do something
                    // …

                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteButton?id=' + id,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: id,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(layer.index);
                                $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                            } else {
                                //layer.msg('删除失败:原因是:' + data.msg);

                                showMessage(data.msg);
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
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                index = layer.open({
                    title: '编辑',
                    type: 1,
                    shade: 0.2,
                    skin: 'layui-layer-molv', //样式类名
                    maxmin: true,
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#ButtonForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        //document.getElementById('ButtonName').disabled = true;
                        document.getElementById('ButtonEvent').disabled = true;
                        document.getElementById('ButtonCode').disabled = true;
                        $('#ButtonCode').val(data.ButtonCode);
                        $('#ButtonName').val(data.ButtonName);
                        $('#ButtonEvent').val(data.ButtonEvent);
                        $('#ButtonType').val(data.ButtonType);
                        $('#ButtonNotes').val(data.ButtonNotes);
                        $("input[name=ButtonState][value=1]").attr("checked", data.ButtonState == 1 ? true : false);
                        $("input[name=ButtonState][value=0]").attr("checked", data.ButtonState == 0 ? true : false);
                        // 获取按钮元素
                        var button = document.querySelector('input[name="ButtonStateSwitch"]');

                        // 根据 buttonState 的值改变按钮的状态
                        if (data.ButtonState == 1) {
                            button.checked = true;
                        } else {
                            button.checked = false;
                        }
                        Rootid = data.ID;
                        form.render();  //重新渲染表单
                    },
                    btn: ["确认", "关闭"],
                    btn1() {
                        Submit();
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
    Table.on('toolbar(ButtonTableFilter)', function (obj) {
        var data = Table.checkStatus('ButtonTable')
        var id = data.data.length > 0 ? data.data[0].ID : 0;
        const ev = obj.event;
        switch (true) {
            case ev == "add":
                // 重置清空
                Rootid = "0";//主节点ID
                index = layer.open({
                    title: '新增按钮',
                    type: 1,
                    shade: 0.2,
                    maxmin: true,
                    skin: 'layui-layer-molv', //样式类名
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#ButtonForm'),
                    btn: ["确认", "关闭"],
                    btn1() {
                        Submit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });

                document.getElementById('ButtonName').disabled = false;
                document.getElementById('ButtonEvent').disabled = false;
                document.getElementById('ButtonCode').disabled = false;
                document.getElementById('ButtonCode').value = null;
                document.getElementById('ButtonName').value = null;
                document.getElementById('ButtonEvent').value = null;
                //document.getElementById('ButtonIcon').value = null;
                //document.getElementById('icon').className = "fa fa-hand-pointer-o";
                document.getElementById('ButtonNotes').value = null;
                document.getElementById('ButtonState').value = 1;
                document.querySelector('input[name="ButtonStateSwitch"]').checked = true;
                //document.getElementById('panduan').value = null;
                // 重新渲染表单
                form.render();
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
            case ev == "Del":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                layer.confirm('确定要删除吗?', { skin: 'layui-layer-molv' }, function (index) {
                    // do something
                    // …
                    
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteButton?id=' + id,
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
                return false;
                break;
            case ev == "edit":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                $(window).on("resize", function () {
                    layer.full(index);
                });
                return false;
                break;
        }
    });
    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {
        console.log(data.field.ButtonName);
        //执行搜索重载
        Table.reload('ButtonTable', {
            page: {
                curr: 1
            }
            , where: {
                ButtonName: data.field.ButtonNameChaXun
            }
        }, 'data');
        return false;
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
    layui.use(['form', 'upload'], function () {
        var form = layui.form;
        var upload = layui.upload;

       
        form.render(); // 更新全部
    });
    $("#icon").click(function () {
        openIconList();
    });
    $("#selIcon li").click(function () {
        $("#icon").attr("class", $(this).attr("class"));
        $("#Iconic").val($(this).attr("class"));
        alert($("#Iconic").val($(this).attr("class")));
        $("#selIcon").hide();
    });



    function Submit() {
        form.submit('Item', function (data) {
            if (document.querySelector('input[name="ButtonStateSwitch"]').checked) {
                data.field.ButtonState = "1";
            }
            else {
                data.field.ButtonState = "0";
            }
            let postdata = {
                ButtonCode: data.field.ButtonCode,
                ButtonName: data.field.ButtonName,
                ButtonEvent: data.field.ButtonEvent,
                //ButtonIcon: document.getElementById('icon').className,
                ButtonIcon: "",
                ButtonNotes: data.field.ButtonNotes,
                ButtonState: data.field.ButtonState,
                ButtonType: data.field.ButtonType,
                ID: Rootid
            };
            //如果用户id不同身份证，用户名不能相同
            for (var i = 0; i < Table.cache.ButtonTable.length; i++) {
                if (postdata.ButtonCode == Table.cache.ButtonTable[i].ButtonCode && postdata.ID != Table.cache.ButtonTable[i].ID) {
                    showMessage('编号已存在');
                    return;
                }
                if (postdata.ButtonName == Table.cache.ButtonTable[i].ButtonName && postdata.ID != Table.cache.ButtonTable[i].ID) {
                    showMessage('名称已存在');
                    return;
                }
            }
            $.ajax({
                type: 'POST',
                url: '/SysManager/InsertButton',
                contentType: 'application/json',
                dataType: 'json',
                data: JSON.stringify(postdata),
                success: function (data) {
                    if (data.Succeed) {
                        layer.close(index); // 使用保存的索引来关闭弹窗
                        $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                    } else {
                        layer.msg('保存失败:原因是:' + data.msg);
                    }
                },
                error: function () {
                    layer.msg('失败');
                }
            });

        });
    }
});
function openIconList() {
    var index = layer.open({
        title: '新增图标',
        type: 1,
        shade: 0.2,
        maxmin: true,
        shadeClose: false,
        skin: 'layui-layer-molv', //样式类名
        area: ['65%', '65%'],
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
