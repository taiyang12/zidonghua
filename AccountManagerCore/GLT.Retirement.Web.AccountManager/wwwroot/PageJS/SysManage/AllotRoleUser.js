var cins;
var Items = new Array();
var btnid = new Array();
var DeptList2;
var quanju = new Array();//全局
layui.use(['jquery', 'table', 'form', 'xmSelect'], function () {
    var form = layui.form,
        $ = layui.$,
        Table = layui.table,
        xmSelect = layui.xmSelect;

    var whereData = {
        UserName: $("#Name").val(),
        UserState: 1,
    };

    btnid = GetRoleUser($("#Role").val());

    form.render();  //重新渲染表单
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
    GetDeptList2();
    Table.render({
        elem: '#UserTable',
        url: '/SysManager/GetUserDataGrid?UserName=' + $("#UserName").val() +"&UserState=1",
        defaultToolbar: ['', ''],
        method: 'post',
        cols: [[
            { type: "checkbox", width: 50 },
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
            { title: '状态', field: 'UserState', align: 'center', templet: function (d) { return UserStateIntFormatter(d.UserState) } }
        ]],
        limits: [10, 15, 20, 25, 50, 100],
        limit: 10,
        page: true,
        even: true,
        skin: 'nob',// 无边框风格
        size: 'lg',// 大尺寸
        done: function (res, curr, count) {
            quanju = res.data;
            for (var i = 0; i < res.data.length; i++) {
                for (var j = 0; j < btnid.length; j++) {
                    //数据id和要勾选的id相同时checkbox选中
                    if (res.data[i].UserID == btnid[j]) {
                        //这里才是真正的有效勾选
                        res.data[i]["LAY_CHECKED"] = 'true';
                        //找到对应数据改变勾选样式，呈现出选中效果
                        var index = res.data[i]['LAY_INDEX'];
                        $('tr[data-index=' + index + '] input[type="checkbox"]').prop('checked', true);
                        $('tr[data-index=' + index + '] input[type="checkbox"]').next().addClass('layui-form-checked');
                    }
                }
            }
            form.render();
        }

    });
    Table.on('row(UserTableFilter)', function (obj) {
        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');
        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });
    form.on('submit(data-search-btn)', function (data) {
        //执行搜索重载
        Table.reload('UserTable', {
            page: {
                curr: 1
            }
            , where: {
                UserName: data.field.UserName,
                UserState:1
            }
        }, 'data');
        return false;
    });
    //表格点击事件
    Table.on('checkbox(UserTableFilter)', function (obj) {
        Items = [];
        let checkStatus = Table.checkStatus('UserTable'), data = checkStatus.data; //获取选中的数据
        if (obj.checked == true) {
            if (obj.type == 'one') {
                btnid.push(obj.data.UserID);
            } else {
                for (var i = 0; i < quanju.length; i++) {
                    btnid.push(quanju[i].UserID);
                    removeDuplicate(btnid);
                }
            }
        } else {
            if (obj.type == 'one') {
                for (var i = 0; i < btnid.length; i++) {
                    if (btnid[i] == obj.data.UserID) {
                        removeByValue(btnid, btnid[i]);//调用自定义的根据值移除函数
                    }
                }
            } else {
                removeDuplicate(btnid);
                for (var i = 0; i < btnid.length; i++) {
                    for (var j = 0; j < quanju.length; j++) {
                        if (btnid[i] == quanju[j].UserID) {
                            //新建一个数组接收循环出来的数组
                            Items.push(quanju[j].UserID); 
                        }
                    }
                }
                btnid = btnid.filter((item) => {
                    // 如果 item 不在 arrayToRemove 中，则保留它
                    return !Items.includes(item);
                });
            }

        }
    });
    form.on('submit(saveBtn)', function (obj) {
        var btnids = btnid.length > 0 ? btnid : "0";
        console.log(btnids);
        //if (btnids == '0') { layer.msg('请选择需要分配的用户', { icon: 5 }); return false }
        layer.confirm('确定要分配所选的用户吗?', { icon: 3, title: '提示' }, function (index) {
            let postdata = {
                RoleUser: btnids,
                Role: $("#Role").val(),
            };
            $.ajax({
                type: 'POST',
                url: '/SysManager/AllotUserRole',
                contentType: 'application/json',
                dataType: 'json',
                data: JSON.stringify(postdata),
                success: function (data) {
                    if (data.Succeed) {
                        var iframeIndex = parent.layer.getFrameIndex(window.name);
                        parent.layer.close(iframeIndex);
                        layer.msg('成功');
                    } else {
                        layer.alert('保存失败:原因是:' + data.msg, {
                            skin: 'layui-layer-molv' //样式类名
                            , closeBtn: 0
                        });
                    }
                },
                error: function () {
                    layer.msg('请选择菜单', { icon: 5 });
                }
            });
        });
        return false;
    });
});

function GetRoleUser(Roleid) {
    $.ajaxSettings.async = false;
    let postdata = {
        Role: $("#Role").val(),
    };
    $.ajax({
        type: 'POST',
        url: '/SysManager/GetRoleUser',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(postdata),
        success: function (data) {
            if (data.Succeed) {
                btnid = data.data;
            } else {
                btnid = 0;
            }
        },
        error: function () {
            btnid = 0;
        }
    });

    return btnid;
}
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

function removeByValue(arr, val) {
    for (var i = 0; i < arr.length; i++) {
        if (arr[i] == val) {
            arr.splice(i, 1);
            break;
        }
    }
}
function removeDuplicate(arr) {
    let len = arr.length
    for (let i = 0; i < len; i++) {
        for (let j = i + 1; j < len; j++) {
            if (arr[i] === arr[j]) {
                arr.splice(j, 1)
                len-- // 减少循环次数提高性能
                j-- // 保证j的值自加后不变
            }
        }
    }
    return arr
}