var cins;
var Items = new Array();
var btnid = new Array();
var quanju = new Array();//全局
layui.use(['jquery', 'table', 'form'], function () {
    var form = layui.form,
        $ = layui.$,
        Table = layui.table;

    var whereData = {
        ButtonName: $("#ButtonNameChaXun").val(),
        ButtonState: 1
    };

    btnid = GetMenuBtn($("#menu").val());

    GetDataSave();
    form.render();  //重新渲染表单

    function GetDataSave() {
        Table.render({
            elem: '#ButtonTable',
            url: '/SysManager/GetButtonsDataGrid',
            defaultToolbar: ['', ''],
            where: {
                ButtonName: $("#ButtonNameChaXun").val(),
                ButtonState: 1
            },
            method: 'post',
            cols: [[
                { type: "checkbox", width: 50 },
                { field: "id", title: "序号", hide: "true" },
                { title: '编号', field: 'ButtonCode', align: 'center' },
                { title: '名称', field: 'ButtonName', align: 'center' },
                { title: '事件', field: 'ButtonEvent', align: 'center' },
                {
                    field: 'ButtonIcon', title: '图标', width: 60,
                    templet: function (d) {
                        return d.F_Icon == "" ? "<i class=\"fa \"></i>" : "<i class=\"fa " + d.ButtonIcon + "\"></i>";
                    }
                },
                { title: '按钮类型', field: 'ButtonType', align: 'center', templet: function (d) { return ButtonIntFormatter(d.ButtonType) } },
                { title: '备注', field: 'ButtonNotes', align: 'center' },
                { title: '状态', field: 'ButtonState', align: 'center', templet: function (d) { return StateNoFormatter(d.ButtonState) } },
            ]],
            id: 'ButtonTable',
            limits: [10, 15, 20, 25, 50, 100],
            limit: 10,
            page: true,
            skin: 'line',
            done: function (res, curr, count) {
                textid = res.data;
                quanju = res.data;

                for (var i = 0; i < res.data.length; i++) {
                    for (var j = 0; j < btnid.length; j++) {
                        //数据id和要勾选的id相同时checkbox选中
                        if (res.data[i].ID == btnid[j]) {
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
        Table.on('row(ButtonTableFilter)', function (obj) {
            //选中行样式
            obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');
            //选中radio样式
            obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
        });
    }
    form.on('submit(data-search-btn)', function (data) {
        //执行搜索重载
        Table.reload('ButtonTable', {
            page: {
                curr: 1
            }
            , where: {
                ButtonName: data.field.ButtonNameChaXun,
                ButtonState: 1
            }
        }, 'data');
        return false;
    });
    //表格点击事件
    Table.on('checkbox(ButtonTableFilter)', function (obj) {
        Items = [];
        let checkStatus = Table.checkStatus('ButtonTable'), data = checkStatus.data; //获取选中的数据
        if (obj.checked == true) {
            if (obj.type == 'one') {
                btnid.push(obj.data.ID);
            } else {
                for (var i = 0; i < quanju.length; i++) {
                    btnid.push(quanju[i].ID);
                    removeDuplicate(btnid);
                }
            }
        } else {
            if (obj.type == 'one') {
                for (var i = 0; i < btnid.length; i++) {
                    if (btnid[i] == obj.data.ID) {
                        removeByValue(btnid, btnid[i]);//调用自定义的根据值移除函数
                    }
                }
            } else {
                removeDuplicate(btnid);
                for (var i = 0; i < btnid.length; i++) {
                    for (var j = 0; j < quanju.length; j++) {
                        if (btnid[i] == quanju[j].ID) {
                            //新建一个数组接收循环出来的数组
                            Items.push(quanju[j].ID);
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



    //自定义方法，根据值去移除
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
    form.on('submit(saveBtn)', function (obj) {
        var btnids = btnid.length > 0 ? btnid : "0";
       // if (btnids == '0') { layer.msg('请选择需要要分配的按钮', { icon: 5 }); return false }
        layer.confirm('确定要分配所选的按钮吗?', { icon: 3, title: '提示' }, function (index) {
            let postdata = {
                menubtn: btnids,
                menu: $("#menu").val(),
            };
            $.ajax({
                type: 'POST',
                url: '/SysManager/SaveMenuBtn',
                contentType: 'application/json',
                dataType: 'json',
                data: JSON.stringify(postdata),
                success: function (data) {
                    if (data.Succeed) {
                        var iframeIndex = parent.layer.getFrameIndex(window.name);
                        parent.layer.close(iframeIndex);
                        var iframes = top.$(".layui-show>iframe");
                        if (iframes.length > 0) {
                            iframes[0].contentWindow.$('button[lay-filter="search"]').click();
                        }
                        layer.msg('成功', { icon: 1 });
                        $('button[lay-filter="search"]').click();//按钮刷新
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

function GetMenuBtn(menuid) {
    let postdata = {
        menu: menuid,
    };
    $.ajax({
        type: 'POST',
        async: false,
        url: '/SysManager/GetMenuBtn',
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify(postdata),
        success: function (data) {
            if (data.Succeed) {
                if (data.data == undefined) {
                    btnid = [];
                }
                else {
                    btnid = data.data;
                }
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