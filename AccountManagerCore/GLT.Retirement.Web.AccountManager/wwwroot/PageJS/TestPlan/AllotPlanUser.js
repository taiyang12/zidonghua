var cins;
var Items = new Array();
var btnid = new Array();
var DeptList2;
var quanju = new Array();//全局
layui.use(['jquery', 'table', 'form', 'xmSelect', 'RequestTool', 'LayerTool'], function () {
    var form = layui.form,
        $ = layui.$,
        Table = layui.table,
        xmSelect = layui.xmSelect,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    var whereData = {
        UserName: $("#Name").val(),
        UserState: 1,
    };

    let act = layui.url().search.Key;

    RequestTool.PostSync("/TestPlan/GetUserPlan?Key=" + act, (res) => {
        if (res.Succeed) {
            btnid = res.data;
        }
    }, {});
    form.render();  //重新渲染表单

    Table.render({
        elem: '#UserTable',
        url: '/SysManager/GetUserDataGrid?UserName=' + $("#UserName").val() + "&UserState=1",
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
                if (btnid.length > 0) {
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
                UserState: 1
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
        if (btnids == '0') { layer.msg('请选择需要分配的用户', { icon: 5 }); return false }
        layer.confirm('确定要分配所选的用户吗?', { icon: 3, title: '提示' }, function (index) {
            let postdata = {
                PlanUser: btnids,
                Plan: act,
            };

            var addCallBack = function (data) {
                if (data.Succeed) {
                    close();
                }
                else {
                    LayerTool.ShowSuccessMessage(data.msg, false, null);
                    return false;
                }
            }

            RequestTool.PostRequest('/TestPlan/AllotPlanRole', JSON.stringify(postdata), addCallBack, "submit");
        });
        return false;
    });
    function close() {
        layer.msg('成功', { icon: 1 });
        var iframeIndex = parent.layer.getFrameIndex(window.name);
        parent.layer.close(iframeIndex);
        var iframes = top.$(".layui-show>iframe");
        if (iframes.length > 0) {
            iframes[0].contentWindow.$('button[lay-filter="data-search-btn"]').click();
        }
    }
});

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