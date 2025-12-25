var cins;
var Items = new Array();
var btnid = new Array();
var quanju = new Array();//全局

layui.use(['jquery', 'table', 'form', 'laydate', 'RequestTool', 'LayerTool', 'xmSelect',], function () {
    var form = layui.form,
        $ = layui.$,
        laydate = layui.laydate,
        Table = layui.table,
        layer = layui.layer,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool,
        xmSelect = layui.xmSelect;

    let parentId = layui.url().search.parentId;
    let context = decodeURIComponent(layui.url().search.context);

    RequestTool.PostRequest("/TestMachine/GetOneMachine?key=" + parentId, {}, (res) => {
        if (res.Succeed) {
            $("#MachineName").html(res.data.Name);
            $("#SeriesNo").html(context);
        }
    });

    Table.render({
        elem: '#CommandTable',
        url: '/TestCommand/GetCommandData',
        toolbar: '#Vaccinetoolbar',
        cols: [[//列配置对象bar
            { field: 'button', title: '操作', toolbar: "#bar" },
            { field: "ID", title: "序号", width: 150, hide: "true" },
            { field: "Name", title: "指令名称", width: 150 },
            { field: "SeriesNo", title: "系列名称", width: 50 },
            { field: "ActName", title: "指令", width: 150 },
            {
                field: "CommandType", title: "指令类型", width: 150, templet: function (d) { return CommandFormatter(d.CommandType) }
            },
            { field: "CheckValue", title: "校验值", width: 150 },
            { field: "CheckBit", title: "校验位", width: 150 },
            { field: "Sort", title: "排序", width: 150 },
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
            SeriesNo: context,
        },
        height: 300
    });

    // 已选择
    Table.render({
        elem: '#OwnerTable',
        data: [],
        css: [ // 设置单元格样式

            // 取消默认的溢出隐藏，并设置适当高度
            '.layui-table-cell{height: 50px; line-height: 40px;}',
            '.layui-table-cell .layui-colorpicker{width: 38px; height: 38px;}',
            '.layui-table-cell select{height: 36px; padding: 0 5px;}'
        ].join(''),
        cols: [[
            { field: 'button', title: '操作', toolbar: "#barDel" },
            { field: "ID", title: "序号", width: 150, hide: "true" },
            { field: "SeriesNo", title: "系列名称", width: 150 },
            { field: "Name", title: "指令名称", width: 150 },
            { field: "ActName", title: "指令", width: 150 },
            {
                field: "CommandType", title: "指令类型", width: 150, templet: function (d) { return CommandFormatter(d.CommandType) }
            },
            { field: "CheckValue", title: "校验值", width: 150 },
            { field: "CheckBit", title: "校验位", width: 150 },
            { field: "Sort", title: "排序", width: 150 },
        ]],
        height: 300,
        totalRow: true,
        done: function (res, curr, count) {
            laydate.render({
                elem: '#VaccineNextTime'
                , btns: ['clear', 'now']
                , value: GetTime()
                , trigger: 'click',
                min: -0,
                format: 'yyyy-MM-dd'
            });
        }
    });

    Table.on('tool(CommandTableFilter)', function (obj) {
        var data = obj.data;
        if (obj.event === 'add') {

            // 遍历当前表格数据，更新FamilyMembersrelationship的值
            var oldData = Table.cache['OwnerTable'] || {};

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

    Table.on('tool(OwnerTableFilter)', function (obj) {
        var data = obj.data;
        if (obj.event === 'Del') {

            // 获取表格当前所有行数据
            var oldData = Table.cache.OwnerTable;

            // 遍历当前表格数据，更新FamilyMembersrelationship的值

            layer.confirm('确认要删除吗?', {
                icon: 3, title: '提示', skin: 'layui-layer-molv'
            }, function (index) {
                var cacheData = Table.cache['OwnerTable'] || {};
                obj.del();//①移除这一行
                var rowIndex = obj.tr.attr("data-index"); //获取行索引
                cacheData.splice(rowIndex, 1);  //②彻底移除元素，从缓存里移除这一行
                layer.close(index);//关闭弹窗
            });
        }
    });

    form.render();  //重新渲染表单

    ///获取右侧列表

    Table.on('row(CommandTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });

    var Sms = 0;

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
            MachineID: parentId,
            SeriesNo: context,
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
            RequestTool.PostRequest('/TestPlan/SavePlan', para, addCallBack);
        });
        return false;
    });

    $('#closeBtn').click(function () {
        LayerTool.CloseChildrenPage();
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
        console.log(oldData);
        const newData = oldData.filter(row => row.ActName);
        return newData;
    }
});