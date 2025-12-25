layui.use(['jquery', 'form', 'table', 'dtree', 'soulTable', 'xmSelect','RequestTool', 'LayerTool'], function () {
    var $ = layui.jquery,
        form = layui.form,
        Table = layui.table,
        dtree = layui.dtree,
        xmSelect = layui.xmSelect,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    var treeid = "";//节点ID
    var treeCode = "";//节点ID

    var Rootid;//主节点ID
    var parentId = "";//主节点ID
    var context = "";//主节点ID
    var nodeId = "";//主节点ID
    var level = "";//主节点ID

    //默认查询条件
    var GridWhere = {
        Name: $("#txt_keyword").val(),
        itemId: treeid
    };

    // 初始化树
    var DictTree = dtree.render({
        elem: "#DictTree",
        height: 'full-15',
        width: '200px',
        method: "POST",
        skin: "laySimple",
        async: true,
        line: true,  // 显示树线
        scroll: "#toolbarDiv", // 绑定div元素
        icon: ["0", "-1"],  // 显示非最后一级节点图标，隐藏最后一级节点图标
        initLevel: 1,
        record: true,
        url: "/TestCommand/GetTreeData", // 使用url加载（可与data加载同时存在）
    });

    // 绑定节点点击
    dtree.on("node('DictTree')", function (obj) {
        parentId = obj.param.parentId;
        context = obj.param.context;
        nodeId = obj.param.nodeId;
        level = obj.param.level;

        //执行搜索重载
        Table.reload('SettingTable', {
            page: {
                curr: 1
            }
            , where: {
                ActName: $('#DictName').val(),
                nodeId: nodeId,
                level: level,
                SeriesNo: context,
                CommandType: $('input[name="BaseType"]:checked').val(),
            }
        }, 'data');
        return false;
    });
    GridData();

    // 监听搜索操作
    form.on('submit(data-search-btn)', function (data) {

        //执行搜索重载
        Table.reload('SettingTable', {
            page: {
                curr: 1
            }
            , where: {
                ActName: $('#DictName').val(),
                nodeId: nodeId,
                level: level,
                SeriesNo: context,
                CommandType: $('input[name="BaseType"]:checked').val(),
            }
        }, 'data');
        return false;
    });
    Table.on('row(SettingTableFilter)', function (obj) {

        //选中行样式
        obj.tr.addClass('layui-table-click').siblings().removeClass('layui-table-click');

        //选中radio样式
        obj.tr.find('i[class="layui-anim layui-icon"]').trigger("click");
    });
    Table.on('toolbar(SettingTableFilter)', function (obj) {
        var data = Table.checkStatus('SettingTable')
        var id = data.data.length > 0 ? data.data[0].ID : 0;
        const ev = obj.event;

        switch (true) {
            case ev == "add":
                Rootid = "";
                if (parentId == "-1") {
                    layer.msg('不能直接在主机下添加命令,请选择主机型号');
                    return;
                }
                if (parentId == "") {
                    layer.msg('请选择主机');
                    return;
                }
                $('#Name').val("");
                var index = layer.open({
                    title: '新增指令',
                    skin: 'layui-layer-molv', //样式类名
                    type: 2,
                    shade: 0.2,
                    maxmin: false,
                    shadeClose: false,
                    area: ['25%', '70%'],// 宽 高
                    content: '/TestCommand/Commands?parentId=' + parentId + "&context=" + context
                });
                return false;
                break;
            case ev == "Renewal":
                if (parentId == "-1") {
                    layer.msg('不能直接在主机下生成测试计划,请选择主机型号');
                    return;
                }
                if (parentId == "") {
                    layer.msg('请选择主机');
                    return;
                }
                var index = layer.open({
                    title: false,
                    skin: 'layui-layer-molv', //样式类名
                    type: 2,
                    shade: 0.2,
                    offset: 'r',
                    anim: 'slideLeft', // 从右往左
                    maxmin: false,
                    shadeClose: false,
                    closeBtn: 0,
                    area: ['70%', '100%'],
                    content: '/TestCommand/ActPlan?parentId=' + parentId + "&context=" + context
                });
                return false;
                break;
            case ev == "Composition":
                if (parentId == "-1") {
                    layer.msg('不能直接在主机下添加命令,请选择主机型号');
                    return;
                }
                if (parentId == "") {
                    layer.msg('请选择主机');
                    return;
                }
                var index = layer.open({
                    title: false,
                    skin: 'layui-layer-molv', //样式类名
                    type: 2,
                    shade: 0.2,
                    offset: 'r',
                    anim: 'slideLeft', // 从右往左
                    maxmin: false,
                    shadeClose: false,
                    closeBtn: 0,
                    area: ['70%', '100%'],
                    content: '/TestCommand/CompositionCMD?parentId=' + parentId + "&context=" + context
                });
                break;
            case ev == "CopyCmd":
                index = layer.open({
                    title: '编辑',
                    type: 1,
                    shade: 0.2,
                    skin: 'layui-layer-molv', //样式类名
                    maxmin: false,
                    shadeClose: false,
                    area: ['20%', '40%'],
                    content: $('#CopyForm'),
                    btn: ["立即复制", "关闭"],
                    btn1() {
                        Submit()
                    },
                    btn2() {
                        layer.closeAll();
                    }
                });

                break;
        }
    });

    //下拉树
    var CopyFromlst = xmSelect.render({
        el: '#CopyFrom',
        radio: true,
        model: { label: { type: 'text' } },
        clickClose: true,
      
        height: '150px',
        data: []
    });

    //下拉树
    var CopyTolst = xmSelect.render({
        el: '#CopyTo',
        radio: true,
        model: { label: { type: 'text' } },
        clickClose: true,
     
        height: '150px',
        data: []
    });
    GetTreeList();
    function GetTreeList() {
        RequestTool.PostSync("/TestCommand/GetCopyData", (res) => {
            if (res.Succeed) {
                CopyTolst.update({
                    data: res.data,
                    autoRow: true,
                });
                CopyFromlst.update({
                    data: res.data,
                    autoRow: true,
                });
            }
        }, {});
    };
    function Submit() {

        //监听提交
        form.submit('Item', function (data) {
            var CopyFrom = CopyFromlst.getValue()[0].name;
            var CopyTo = CopyTolst.getValue()[0].name;
            if (CopyFrom == CopyTo) {
                layer.msg('不能相同系列进行复制');
                return;
            }

            let pos = {
                CopyFrom: CopyFrom,
                CopyTo: CopyTo,
            };
            layer.confirm('确定要复制吗?', { skin: 'layui-layer-molv', icon: 3, title: '提示' }, function (index) {
                var addCallBack = function (data) {
                    if (data.Succeed) {
                        layer.alert("成功!", {
                            skin: 'layui-layer-molv' //样式类名
                            , closeBtn: 0
                        });
                        $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                        layer.closeAll();
                    }
                    else {
                        return false;
                    }

                    //解除禁用
                }
                RequestTool.PostRequest('/TestCommand/CopyCommand', JSON.stringify(pos), addCallBack, "abc");
            });
        })
    };

    //操作列
    Table.on('tool(SettingTableFilter)', function (obj) { // 双击 toolDouble
        var data = obj.data; // 获得当前行数据
        var id = data.ID;

        const ev = obj.event;
        switch (true) {
            case ev == "edit":
                if (id == 0) {
                    layer.msg('请选择一行', { icon: 5 });
                    return;
                }
                if (parentId == "-1") {
                    layer.msg('不能直接在主机下生成测试计划,请选择主机型号');
                    return;
                }
                if (parentId == "") {
                    layer.msg('请选择主机');
                    return;
                }
                if (data.CommandType == "4" || data.CommandType == 4) {
                    var index = layer.open({
                        title: false,
                        skin: 'layui-layer-molv', //样式类名
                        type: 2,
                        shade: 0.2,
                        offset: 'r',
                        anim: 'slideLeft', // 从右往左
                        maxmin: false,
                        shadeClose: false,
                        closeBtn: 0,
                        area: ['70%', '100%'],
                        content: '/TestCommand/CompositionCMD?parentId=' + parentId + "&context=" + context + "&act=" + id,
                    });
                }
                else {
                    var index = layer.open({
                        title: '修改指令',
                        skin: 'layui-layer-molv', //样式类名
                        type: 2,
                        shade: 0.2,
                        maxmin: false,
                        shadeClose: false,
                        area: ['25%', '70%'],// 宽 高
                        content: '/TestCommand/Commands?parentId=' + parentId + "&context=" + context + "&act=" + id,
                    });
                }
                return false;
                break;
            case ev == "del":
                layer.confirm('确定要删除吗?', { skin: 'layui-layer-molv', icon: 3, title: '提示' }, function (index) {
                    var addCallBack = function (data) {
                        if (data.Succeed) {
                            layer.alert("成功!", {
                                skin: 'layui-layer-molv' //样式类名
                                , closeBtn: 0
                            });
                            $('button[lay-filter="data-search-btn"]').click();//按钮刷新
                            layer.closeAll();
                        }
                        else {
                            return false;
                        }

                        //解除禁用
                    }
                    RequestTool.PostRequest('/TestCommand/DelCommand?Key=' + id, {}, addCallBack, "abc");
                });
                break;
        }
    });
    form.on('submit(ItemType)', function (data) {
        dtree.reload("DictTree", {
            url: "/Kind/GetTreeData",
        });
        return false;
    });

    //表格获取
    function GridData() {
        Table.render({
            elem: '#SettingTable',
            url: '/TestCommand/GetCommandData',
            toolbar: '#toolbar',
            cellMinWidth: 100,//最小宽度
            where: {
                ActName: $('#DictName').val(),
                nodeId: nodeId,
                level: level,
                SeriesNo: context,
                CommandType: $('input[name="BaseType"]:checked').val(),
            },
            contentType: 'application/json',
            method: 'post',
            dataType: 'json',
            limit: 10,
            page: true,
            defaultToolbar: [{
                name: 'exports',
                onClick: function (obj) {
                    var addCallBack = function (res) {
                        if (res.Succeed) {
                            const blob = base64ToBlob(res.data.FileContents);
                            const url = URL.createObjectURL(blob);
                            const a = document.createElement('a');
                            a.href = url;
                            a.download = context + '命令信息.xlsx'; // 设置下载文件名 型号+命令信息
                            document.body.appendChild(a);
                            a.click();
                            document.body.removeChild(a); // 下载后移除链接元
                        }
                        else {
                            return false;
                        }
                    }
                    RequestTool.PostRequest('/ImpExp/ExportExcel?TypeCode=1&SeriesNo=' + context + '&Mac=' + parentId, {}, addCallBack);
                }
            }],

            //defaultToolbar: ['exports'],
            cols: [[//列配置对象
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

                { title: '操作', toolbar: '#tool' }
            ]],
        });
    }

    form.on('submit(Import)', function (data) {
        if (parentId == "-1") {
            layer.msg('不能直接在主机下导入命令,请选择主机型号');
            return false;
        }
        if (parentId == "") {
            layer.msg('请选择主机');
            return false;
        }
        var index = layer.open({
            title: '批量导入',
            type: 2,
            shade: 0.2,
            maxmin: false,
            skin: 'layui-layer-molv', //样式类名
            shadeClose: false,
            area: ['70%', '80%'],
            content: '/ImpExp/Index?TypeCode=1' + '&Mac=' + parentId + "&SeriesNo=" + context,
        });
        return false;
    });
});