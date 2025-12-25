var cins;
var Items = new Array();
var btnid = new Array();
var quanju = new Array();//全局

layui.use(['jquery', 'table', 'form', 'laydate', 'RequestTool', 'LayerTool', 'xmSelect'], function () {
    var form = layui.form,
        $ = layui.$,
        laydate = layui.laydate,
        Table = layui.table,
        layer = layui.layer,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    let parentId = layui.url().search.Key;
    let MachineID = 0;
    RequestTool.PostRequest("/TestPlan/GetPlan?key=" + parentId, {}, (res) => {
        if (res.Succeed) {
            $("#MachineName").html(res.data.MachineName);
            $("#SeriesNo").html(res.data.SeriesNo);
            $("#Code").html(res.data.Code);
            $("#Name").val(res.data.Name);
            MachineID = res.data.MachineID;

            //开始插入数据

            //循环出表格
            Table.reload('OwnerTable', {
                data: []
            });

            let OwnerTable = res.data.commandsModels;
            var oldOwnerTable = Table.cache.OwnerTable || [];
            for (var i = 0; i < OwnerTable.length; i++) {

                // 添加新行
                var newRow = {
                    Name: OwnerTable[i].Name,
                    SeriesNo: OwnerTable[i].SeriesNo,
                    ActName: OwnerTable[i].ActName,
                    CommandType: OwnerTable[i].CommandType,
                    CheckValue: OwnerTable[i].CheckValue,
                    CheckBit: OwnerTable[i].CheckBit,
                    Sort: OwnerTable[i].Sort,
                    ID: OwnerTable[i].ID,
                    CommandState: OwnerTable[i].State
                };
                oldOwnerTable.push(newRow);
            }
            Table.reload('OwnerTable', {
                data: oldOwnerTable
            });

            ReadCommand(res.data.SeriesNo);
        }
    });
    function ReadCommand(SeriesNo) {
        Table.render({
            elem: '#CommandTable',
            url: '/TestCommand/GetCommandData',
            toolbar: '#Vaccinetoolbar',
            cols: [[//列配置对象bar
                { field: 'button', title: '操作', toolbar: "#bar" },
                { field: "ID", title: "序号", hide: "true" },
                { field: "Name", title: "指令名称", },
                { field: "SeriesNo", title: "系列名称", },
                { field: "ActName", title: "指令", },
                {
                    field: "CommandType", title: "指令类型", templet: function (d) { return CommandFormatter(d.CommandType) }
                },
                { field: "CheckValue", title: "校验值" },
                { field: "CheckBit", title: "校验位" },
                { field: "Sort", title: "排序" },
            ]],
            skin: 'line',
            limits: [10, 15, 20, 25, 50, 100],
            limit: 10,
            even: true,
            skin: 'line',
            defaultToolbar: ['', ''],
            cellMinWidth: 100,//最小宽度
            contentType: 'application/json',
            method: 'post',
            dataType: 'json',
            page: true,
            where: {
                nodeId: parentId,
                level: 2,
                SeriesNo: SeriesNo,
            },
        });
    }

    Table.render({
        elem: '#OwnerTable',
        data: [],
        cellMinWidth: 100,//最小宽度
        css: [ // 设置单元格样式

            // 取消默认的溢出隐藏，并设置适当高度
            '.layui-table-cell{height: 50px; line-height: 40px;}',
            '.layui-table-cell .layui-colorpicker{width: 38px; height: 38px;}',
            '.layui-table-cell select{height: 36px; padding: 0 5px;}'
        ].join(''),
        cols: [[
            { field: "ID", title: "序号", hide: "true" },
            { field: 'button', title: '操作', width: 180, toolbar: "#barDel" },
            { field: "Name", title: "指令名称", width: 150 },
            { field: "SeriesNo", title: "系列名称", width: 150 },
            { field: "ActName", title: "指令", width: 150 },
            {
                field: "CommandType", title: "指令类型", templet: function (d) { return CommandFormatter(d.CommandType) }
            },
            {
                field: "CommandState", title: "指令状态", width: 90, templet: function (d) {
                    return d.CommandState == 1 ? '<span class="layui-badge layui-bg-green">正常</span>' : '<span class="layui-badge layui-bg-red">注销</span>';
                }
            },
            { field: "CheckValue", title: "校验值", width: 80 },
            { field: "CheckBit", title: "校验位", width: 80 },
            { field: "Sort", title: "排序", width: 80 },
        ]],
        done: function (res, curr, count) {
        },
    });

    Table.on('tool(OwnerTableFilter)', function (obj) {
        var data = obj.data;

        const ev = obj.event;
        switch (true) {
            case ev == "Del":

                // 获取表格当前所有行数据
                var oldData = Table.cache.OwnerTable;

                // 遍历当前表格数据，更新FamilyMembersrelationship的值
                layer.confirm('确认要删除吗?', {
                    icon: 3, title: '提示', skin: 'layui-layer-molv'
                }, function (index) {
                    var cacheData = layui.table.cache["OwnerTable"];//获取缓存
                    obj.del();//①移除这一行
                    var rowIndex = obj.tr.attr("data-index"); //获取行索引
                    cacheData.splice(rowIndex, 1);  //②彻底移除元素，从缓存里移除这一行
                    layer.close(index);//关闭弹窗
                });
                break;
            case ev == "Cancel":

                if (data.CommandState === 1) {

                    // 更新当前行数据
                    data.CommandState = 0; // 或"1"，根据实际类型

                    // 方法1：局部更新当前行（推荐，更高效）
                    obj.update({
                        CommandState: data.CommandState
                    });
                }
                break;
            case ev == "Undo":
                if (data.CommandState === 0) {

                    // 更新当前行数据
                    data.CommandState = 1; // 或"1"，根据实际类型

                    // 方法1：局部更新当前行（推荐，更高效）
                    obj.update({
                        CommandState: data.CommandState
                    });
                }
                break;
            default:
        }
    });

    Table.on('tool(CommandTableFilter)', function (obj) {
        var data = obj.data;
        if (obj.event === 'add') {

            // 遍历当前表格数据，更新FamilyMembersrelationship的值
            var oldData = Table.cache.OwnerTable || [];

            // 添加新行
            var newRow = {
                CommandType: data.CommandType,
                ActName: data.ActName,
                SeriesNo: data.SeriesNo,
                Name: data.Name,
                ID: data.ID,
                CheckValue: data.CheckValue,
                CheckBit: data.CheckBit,
                Sort: data.Sort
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
        }
    });
    form.render();  //重新渲染表单

    $('#OpenCmd').on('click', function () {
        var index = layer.open({
            title: '命令',
            type: 1,
            shade: 0.2,
            maxmin: true,
            shadeClose: false,
            skin: 'layui-layer-molv', //样式类名
            area: ['80%', '80%'],
            content: $('#ItemForm'),
        });
        return false;
    });

    function checkDuplicate(newData) {
        const phoneSet = new Set();
        for (const row of newData) {
            if (phoneSet.has(row.Name) && row.Name) {
                return true;
            }
            phoneSet.add(row.Name);
        }
        return false;
    }

    // 检查表格中是否存在数据
    function checkTableDataExist(newData) {
        return newData.length > 0;
    }

    // ---
    // 删除空行
    function removeEmptyRows() {
        var oldData = layui.table.cache["OwnerTable"];//获取缓存

        const newData = oldData.filter(row => row.ActName);
        return newData;
    }
    $('#closeBtn').click(function () {
        LayerTool.CloseChildrenPage();
    });

    form.on('submit(saveBtn)', function (obj) {
        if ($("#Name").val() == "" || $("#Name").val() == undefined || $("#Name").val() == '') {
            layer.msg('请输入计划名称', { icon: 5 }); return false
        }

        // 删除空行
        const newData = removeEmptyRows();
        if (newData.length <= 0) { layer.msg('请选择需要的指令', { icon: 5 }); return false }

        // 将处理后的表格数据放入请求参数中
        // 提示未填写内容
        let TuoYangRenTable = layui.table.cache["OwnerTable"];//获取缓存

        //开始组织参数
        let para = {
            commands: TuoYangRenTable,
            Code: $("#Code").text(),
            Name: $("#Name").val(),
            Plan: parentId,
            MachineID: MachineID,
            SeriesNo: $("#SeriesNo").text(),
        };

        layer.confirm(`确认保存${$("#Name").val()}吗?`, {
            icon: 3, title: '提示', skin: 'layui-layer-molv'
        }, function (index) {
            var addCallBack = function (data) {
                if (data.Succeed) {
                    var iframeIndex = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(iframeIndex);
                    var iframes = top.$(".layui-show>iframe");
                    if (iframes.length > 0) {
                        iframes[0].contentWindow.$('button[lay-filter="data-search-btn"]').click();
                    }
                    layer.msg('成功', { icon: 1 });
                    $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                }
                else {
                    layer.msg('失败' + data.msg);
                }
            }
            RequestTool.PostRequest('/TestPlan/EditPlan', para, addCallBack);
        });
        return false;
    });
});