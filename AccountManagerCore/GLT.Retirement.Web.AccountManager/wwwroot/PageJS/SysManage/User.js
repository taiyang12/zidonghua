var columns;
var DeptList;
var DeptList2;
var index;
layui.use(['jquery', 'form', 'table', 'layer', 'xmSelect'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        xmSelect = layui.xmSelect;

    //自定义验证规则
    form.verify({
        identity: [/^\d{15}(\d{2}[0-9xX])?$/, '请输入正确的身份证号'],
        phone: [/^1[3456789]\d{9}$/, '请输入正确的手机号']
    });

    //GetText();
    var Rootid;
    var whereData = {
        UserName: $("#UserNameChaXun").val(),
        UserCode: $("#UserCodeChaXun").val(),
        UserMobile: $("#UserMobileChaXun").val(),
        UserState: $("#UserStateChaXun").val()
    };
    var timestamp = new Date().getTime();
    Table.render({
        elem: '#UserTable',
        url: '/SysManager/GetUserDataGrid?timestamp=' + timestamp,

        //cellMinWidth: 100,//最小宽度
        where: {
            jObject: JSON.stringify(whereData)
        },
        method: 'post',
        toolbar: '#toolbar',
        defaultToolbar: ['exports', 'print'],
        cols: [[

            //{ type: "radio", width: 50 },
            { field: "UserID", title: "序号", hide: "true" },
            { title: '用户名', field: 'UserCode', align: 'center' },
            { title: '姓名', field: 'UserName', align: 'center' },
            { title: '性别', field: 'UserGender', align: 'center', templet: function (d) { return sexIntFormatter(d.UserGender) } },
            { title: '手机号', field: 'UserMobile', align: 'center' },
            { title: '身份证', field: 'UserIDCard', align: 'center', hide: true },
            { title: '地址', field: 'UserAddress', align: 'center', hide: true },
            { title: '邮箱', field: 'UserMail', align: 'center', hide: true },
            { title: '角色', field: 'RoleName', align: 'center' },
            {
                title: '部门',
                field: 'UserDeptID',
                align: 'center',
                templet: function (d) {
                    var DeptTitle = null;
                    for (var i = 0; i < DeptList2.options.data.length; i++) {
                        if (d.UserDeptID == '0') {
                            DeptTitle = "";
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
            { title: '状态', field: 'UserState', align: 'center', templet: function (d) { return UserStateIntFormatter(d.UserState) } },
            { title: '操作', fixed: 'right', toolbar: '#tool', width: '300' }
        ]],
        limits: [10, 15, 20, 25, 50, 100],
        limit: 10,
        page: true,
        skin: 'line',
        even: true,
        done: function (res, curr, count, origin) {
            $('body').on("mouseenter", ".layui-table-body tr", function () {
                $(this).siblings().find("div").css("color", "#666");
                $(this).find("div").css("color", "#4DA1FF");
            });
        }
    });

    //下拉树
    DeptList = xmSelect.render({
        el: '#UserDeptID',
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

    //下拉树
    DeptList2 = xmSelect.render({
        el: '#UserDeptID2',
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

    //需要写在声明之后
    GetDeptList();

    //获取下拉框的数据
    function GetDeptList2() {
        $.ajaxSettings.async = false;
        $.post("/SysManager/GetDeptList2", function (msg) {
            DeptList2.update({
                data: msg.data,
                autoRow: true,
            })

            // 在这里渲染表格
            Table.render({

                // ...
            });
        });
    };

    //需要写在声明之后
    GetDeptList2();
    Table.on('row(UserTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    Table.on('tool(UserTableFilter)', function (obj) {
        var data = obj.data; // 获得当前行数据
        var UserID = data.UserID;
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
                layer.confirm('确定要删除吗?', { skin: 'layui-layer-molv' }, function (index) {

                    // do something
                    // …
                    layer.close(index);
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/DeleteUser?UserID=' + UserID,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: UserID,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(index);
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
            case ev == "initialization":
                layer.confirm('确定要初始化密码为“123456”吗?', { skin: 'layui-layer-molv' }, function (index) {

                    // do something
                    // …
                    layer.close(index);
                    $.ajax({
                        type: 'POST',
                        url: '/SysManager/Userinitialization?UserID=' + UserID,
                        contentType: 'application/json',
                        dataType: 'json',
                        data: UserID,
                        success: function (data) {
                            if (data.Succeed) {
                                layer.close(index);
                                layer.msg('初始化密码成功', { icon: 1 });
                            } else {
                                layer.msg('初始化失败:原因是:' + data.msg);
                            }
                        },
                        error: function () {
                            layer.msg('初始化失败');
                        }
                    });
                });
                return false;
                break;

            case ev == "edit":
                var UserDeptID = data.UserDeptID; // 你已经有的UserDeptID的值
                var DeptTitle = null;
                for (var i = 0; i < DeptList2.options.data.length; i++) {
                    if (DeptList2.options.data[i].value === data.UserDeptID.toString()) {
                        DeptTitle = DeptList2.options.data[i].name;
                    }
                }
                if (data.UserDeptID == 0) {
                    DeptTitle = "依电科技";
                }
                index = layer.open({
                    title: '编辑',
                    type: 1,
                    shade: 0.2,
                    skin: 'layui-layer-molv', //样式类名
                    maxmin: true,
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#UserForm'),
                    success: function (layero, index) {//弹出层打开后的回调函数,数据回显
                        document.getElementById('passwordItem').style.display = 'none';
                        document.getElementById('confirmPwdItem').style.display = 'none';
                        $('#UserCode').val(data.UserCode);

                        //$('#UserPwd').val(data.UserPwd);
                        //$('#ConfirmPwd').val(data.UserPwd);
                        $('#UserPwd').val(null);
                        $('#ConfirmPwd').val(null);
                        document.getElementById('UserPwd').removeAttribute('lay-verify');
                        document.getElementById('ConfirmPwd').removeAttribute('lay-verify');
                        $('#UserName').val(data.UserName);
                        $("input[name=UserGender][value=1]").attr("checked", data.UserGender == 1 ? true : false);
                        $("input[name=UserGender][value=0]").attr("checked", data.UserGender == 0 ? true : false);
                        $('#UserMobile').val(data.UserMobile);
                        $('#UserIDCard').val(data.UserIDCard);
                        $('#UserAddress').val(data.UserAddress);
                        $('#UserMail').val(data.UserMail);

                        //$('#UserDeptID').val(data.UserDeptID);
                        DeptList.setValue([{ name: DeptTitle, value: data.UserDeptID.toString() }]);
                        $('#UserState').val(data.UserState);
                        $("input[name=UserStateSwitch]").prop("checked", data.UserState == 1 ? true : false);

                        //form.val('adminform', data[0]);
                        Rootid = data.UserID;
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
                layui.use('form', function () {
                    var form = layui.form;

                    // 监听开关组件的状态改变事件
                    form.on('switch(UserStateSwitch)', function (data) {
                        $('#UserState').val(data.elem.checked ? '1' : '0');
                    });
                });
                $(window).on("resize", function () {
                    layer.close(index);

                    //layer.full(index);
                });

                return false;
                break;
        }
    });
    Table.on('toolbar(UserTableFilter)', function (obj) {
        var data = Table.checkStatus('UserTable')
        var UserID = data.data.length > 0 ? data.data[0].UserID : 0;
        const ev = obj.event;
        switch (true) {
            case ev == "add":

                // 重置清空
                GetDeptList(); //刷新页面
                Rootid = "0";//主节点ID
                index = layer.open({
                    title: '新增用户',
                    type: 1,
                    shade: 0.2,
                    skin: 'layui-layer-molv', //样式类名
                    maxmin: true,
                    shadeClose: false,
                    area: ['40%', '60%'],
                    content: $('#UserForm'),

                    //Item
                    btn: ["确认", "关闭"],
                    btn1() {
                        Submit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });
                document.getElementById('UserPwd').setAttribute('lay-verify', 'required');
                document.getElementById('ConfirmPwd').setAttribute('lay-verify', 'required');

                document.getElementById('passwordItem').style.display = 'block';
                document.getElementById('confirmPwdItem').style.display = 'block';
                document.getElementById('UserCode').value = null;
                document.getElementById('UserPwd').value = null;
                document.getElementById('UserName').value = null;
                document.getElementById('UserMobile').value = null;
                document.getElementById('UserAddress').value = null;
                document.getElementById('UserMail').value = null;
                DeptList.setValue([{ name: '', value: '' }]);
                document.getElementById('UserIDCard').value = null;
                document.getElementById('ConfirmPwd').value = null;
                document.getElementById('UserState').value = 1;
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
        Table.reload('UserTable', {
            page: {
                curr: 1
            }
            , where: {
                UserName: $("#UserNameChaXun").val(),
                UserCode: $("#UserCodeChaXun").val(),
                UserMobile: $("#UserMobileChaXun").val(),
                UserState: document.getElementById('UserStateChaXun').value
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
    function Submit() {

        //监听提交
        form.submit('Item', function (data) {
            if (document.getElementsByName('UserStateSwitch')[0].checked == true) {
                document.getElementById('UserState').value = '1';
            }
            else {
                document.getElementById('UserState').value = '0';
            }
            var userPwd = document.getElementById('UserPwd');
            var value = userPwd.value;

            if ((value.length < 6 || value.length > 100) && Rootid == '0') {
                showMessage('密码长度应在6-100个字符之间');
                return false;
            }
            if (document.getElementById('UserPwd').value != document.getElementById('ConfirmPwd').value) {
                showMessage('输入密码不一致');
                return false;
            }
            let DeptID = DeptList.getValue('UserDeptID');

            if (DeptID[0].value == null || DeptID[0].value == '') {
                showMessage('请填写部门');
                return false;
            }
            let postdata = {
                UserCode: data.field.UserCode,
                UserName: data.field.UserName,
                UserPwd: value,
                UserGender: $('input[name="UserGender"]:checked').val(),
                UserMobile: data.field.UserMobile,
                UserIDCard: data.field.UserIDCard,
                UserAddress: data.field.UserAddress,
                UserMail: data.field.UserMail,
                UserDeptID: DeptID[0].value,
                UserState: document.getElementById('UserState').value,
                UserID: Rootid
            };

            //如果用户id不同身份证，用户名不能相同
            for (var i = 0; i < Table.cache.UserTable.length; i++) {
                if (postdata.UserIDCard != null && postdata.UserIDCard != '' && postdata.UserIDCard == Table.cache.UserTable[i].UserIDCard && postdata.UserID != Table.cache.UserTable[i].UserID) {

                    // 使用弹出框函数
                    showMessage('已存在身份证信息，此人档案已存在!');
                    return;
                }
                if (postdata.UserCode == Table.cache.UserTable[i].UserCode && postdata.UserID != Table.cache.UserTable[i].UserID) {

                    // 使用弹出框函数
                    showMessage('此用户名已存在');
                    return;
                }
                if (postdata.UserMobile == Table.cache.UserTable[i].UserMobile && postdata.UserID != Table.cache.UserTable[i].UserID) {

                    // 使用弹出框函数
                    showMessage('此手机号已存在');
                    return;
                }
            }
            $.ajax({
                type: 'POST',
                url: '/SysManager/InsertUser',
                contentType: 'application/json',
                dataType: 'json',
                data: JSON.stringify(postdata),
                success: function (data) {
                    if (data.Succeed) {
                        layer.close(index);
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