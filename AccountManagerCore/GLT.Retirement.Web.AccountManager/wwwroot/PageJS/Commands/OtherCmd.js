layui.use(['jquery', 'form', 'table', 'layer', 'laydate', 'RequestTool', 'LayerTool', 'upload'], function () {
    var $ = layui.jquery,
        form = layui.form,
        Table = layui.table,
        layer = layui.layer,
        laydate = layui.laydate,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool,
        upload = layui.upload;

    let act = layui.url().search.act;
    let parentId = layui.url().search.parentId;
    let context = decodeURIComponent(layui.url().search.context);
    let imgpath = "";

    ///修改
    if (act != null && typeof (act) != undefined && act != '') {
        var addCallBack = function (res) {
            if (res.Succeed) {
                var cmd = res.data;

                //循环出表格
                Table.reload('OwnerTable', {
                    data: []
                });
                $("#Name").val(res.data.Name);
                $("#Sort").val(res.data.Sort);

                //[{ "CommandType": 2, "ActSort": 1, "CommandState": 0, "ActName": "01050000FF008C3A ", "CmdName": "继电器1路吸合", "Name": null, "CheckBit": null, "CheckValue": null, "imgPath": null, "ID": 0 }, { "CommandType": 2, "ActSort": 2, "CommandState": 0, "ActName": "010500000000CDCA ", "CmdName": "继电器1路关闭", "Name": null, "CheckBit": null, "CheckValue": null, "imgPath": null, "ID": 0 }, { "CommandType": 2, "ActSort": 3, "CommandState": 0, "ActName": "01050001FF00DDFA ", "CmdName": "继电器2路吸合", "Name": null, "CheckBit": null, "CheckValue": "", "imgPath": null, "ID": 0 }, { "CommandType": 2, "ActSort": 4, "CommandState": 0, "ActName": "0105000100009C0A ", "CmdName": "继电器2路关闭", "Name": null, "CheckBit": null, "CheckValue": "", "imgPath": null, "ID": 0 }]
                let OwnerTable = res.data.commands;
                var oldOwnerTable = Table.cache.OwnerTable || [];
                for (var i = 0; i < OwnerTable.length; i++) {

                    // 添加新行
                    var newRow = {
                        CmdName: OwnerTable[i].CmdName,
                        ID: OwnerTable[i].ID,
                        ActName: OwnerTable[i].ActName,
                        CommandType: OwnerTable[i].CommandType,
                        CheckValue: OwnerTable[i].CheckValue,
                        CheckBit: OwnerTable[i].CheckBit,
                    };
                    oldOwnerTable.push(newRow);
                }
                Table.reload('OwnerTable', {
                    data: oldOwnerTable
                });
            }
            else {
                LayerTool.ShowSuccessMessage(data.msg, false, null);
                return false;
            }
        }

        RequestTool.PostRequest('/OtherCommand/GetOneAct?Key=' + act, {}, addCallBack, "submit");
    };

    Table.render({
        elem: '#OwnerTable',
        data: [],
        even: true,
        toolbar: '#toolbar',
        skin: 'line',
        css: [ // 设置单元格样式

            // 取消默认的溢出隐藏，并设置适当高度
            '.layui-table-cell{height: 50px; line-height: 40px;}',
            '.layui-table-cell .layui-colorpicker{width: 38px; height: 38px;}',
            '.layui-table-cell select{height: 36px; padding: 0 5px;}'
        ].join(''),
        cols: [[ // 表头
            { type: 'checkbox', fixed: 'left' }, // 添加复选框
            { type: 'numbers', title: '序号', width: 80, align: 'center', fixed: 'left' }, // 添加序号列
            { field: "ID", title: "序号", width: 150, hide: "true" },
            //{ field: "SeriesNo", title: "系列名称", width: 150 },
            { field: "CmdName", title: "指令名称", width: 150 },
            { field: "ActName", title: "指令内容", width: 150 },
            {
                field: "CommandType", title: "指令类型", width: 150, templet: function (d) { return CommandFormatter(d.CommandType) }
            },
            { field: "CheckValue", title: "校验值", width: 150 },
            { field: "CheckBit", title: "校验位", width: 150 },
            /*            { field: "ActSort", title: "排序", width: 150 },*/
            { field: "img", title: "排序", width: 150, hide: "true" },

        ]]
    });
    form.on('submit(addRow)', function (data) {

        // 遍历当前表格数据，更新FamilyMembersrelationship的值
        var oldData = Table.cache['OwnerTable'] || {};

        // 添加新行
        var newRow = {
            CommandType: data.field.CommandType,
            CmdName: data.field.CmdName,
            ActName: data.field.ActName,
            CheckValue: data.field.CheckValue,
            CheckBit: data.field.CheckBit,
            Sort: data.field.Sort,
            ActSort: data.field.ActSort,
            img: imgpath,
            SeriesNo: context
        };
        oldData.push(newRow);
        if (checkDuplicate(oldData)) {
            oldData.pop();
            layer.alert("已经选择过该指令!", {
                skin: 'layui-layer-molv',
                closeBtn: 0
            });
            return false;
        }

        Table.reload('OwnerTable', {
            data: oldData
        });
        imgpath = "";
        return false;
    });
    function checkDuplicate(newData) {
        const phoneSet = new Set();
        for (const row of newData) {
            if (phoneSet.has(row.ActName) && row.ActName) {
                return true;
            }
            phoneSet.add(row.ActName);
        }
        return false;
    }

    // 删除行
    document.getElementById('deleteRow').onclick = function () {

        // 获取表格当前所有行数据
        var oldData = Table.cache.OwnerTable;

        // 获取选中的行数据
        var selectedRows = oldData.filter(row => row.LAY_CHECKED);

        // 判断是否有选中的行数据，没有则提示用户选择至少一行进行删除
        if (selectedRows.length === 0) {
            layui.layer.msg('请选择至少一行进行删除', { icon: 5 });
            return;
        }

        // 遍历选中的行数据，从表格所有行数据中删除选中的行
        selectedRows.forEach(function (row) {
            oldData.splice(oldData.findIndex(item => item.LAY_INDEX === row.LAY_INDEX), 1);
        });

        // 重新加载表格数据
        Table.reload('OwnerTable', {
            data: oldData
        });
    };

    form.on('submit(saveBtn)', function (data) {
        let OwnerTable = layui.table.cache["OwnerTable"];//获取缓存
        let postdata = [];
        OwnerTable.forEach(function (item, index) {
            let json = {
                CommandType: item.CommandType,
                CmdName: item.CmdName,
                ActName: item.ActName,
                CheckValue: item.CheckValue,
                CheckBit: item.CheckBit,
                ActSort: item.LAY_NUM,
                img: item.imgpath,
                SeriesNo: context
            }
            postdata.push(json);
        });

        //开始组织参数
        let para = {
            commands: postdata,
            Sort: $("#Sort").val(),
            Name: $("#Name").val(),
            MachineID: parentId,
            SeriesNo: context,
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

        if (act != null && typeof (act) != undefined && act != '') {
            para.Act = act;
            RequestTool.PostRequest('/OtherCommand/UpdateCmd', JSON.stringify(para), addCallBack, "submit");
        }
        else {
            RequestTool.PostRequest('/OtherCommand/SaveOtherCmd', JSON.stringify(para), addCallBack, "submit");
        }
        return false;
    });
    function Show() {
        var oldData = Table.cache['OwnerTable'] || {};
        oldData.push(JSON.parse($("#CmdData").val()));
        Table.reload('OwnerTable', {
            data: oldData
        });
        $("#CmdData").val("");
    }

    //工具栏
    Table.on('toolbar(OwnerTableFilter)', function (obj) {
        var data = Table.checkStatus('OwnerTable')
        var id = data.data.length > 0 ? data.data[0].ID : 0;
        const ev = obj.event;
        switch (true) {
            case ev == "Act":

                setting = { title: "选择用户", content: '/SelectControl/SelectCmd', area: ["70%", "80%"] };
                LayerTool.OpenChildrenPage(setting, Show);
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

    //document.getElementById('RoleSave').onclick = function () {
    //    let para = [];

    //    //表格的所有数据
    //    const RoleList = Table.cache.OwnerTable || [];

    //    //是否验证通过
    //    let isNext = false

    //    //验证
    //    RoleList.forEach((row, index) => {
    //        if (!row.Money) {
    //            commonTool.ShowSuccessMessage("请输入充值金额~");
    //            isNext = true
    //            return
    //        }
    //        if (!row.GiveAmount) {
    //            commonTool.ShowSuccessMessage("请输入赠送金额~");
    //            isNext = true
    //            return
    //        }

    //        para.push({
    //            GiveAmount: row.GiveAmount,
    //            Money: row.Money
    //        });
    //    });

    //    // 如果有不满足的项返回
    //    if (isNext) {
    //        return false
    //    }
    //    const body = { Id: Recharge, rechargeRoles: para }

    //    RequestTool.PostRequest('/CardConfig/SaveChargeRole', body, (res) => {
    //        if (res.Succeed) {
    //            LayerTool.ShowSuccessMessage("添加成功", true, null);
    //        } else {
    //            LayerTool.ShowSuccessMessage(res.msg);
    //        }
    //    }, 'Save')
    //};

    $('#closeBtn').click(function () {
        close();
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

    //附件上传
    function uploadFile(elem, FileListId, zhengjianname) {
        upload.render({
            elem: elem,
            number: 1,
            url: '/Upload/UploadFiles',
            size: 10240,
            done: function (res) {
                if (res.Succeed) {
                    $("#file_list_pinggu").text("上传成功");
                    imgpath = res.data[0];
                }
            },
            data: {
                ModuleName: zhengjianname,
                FunctionName: zhengjianname
            },
            accept: 'file'
        });
    }
    uploadFile('#file_btn_pinggu', '#file_list_pinggu', '附件');
});