/**
 * date:2019/08/16
 * author:Mr.Chung
 * description:此处放layui自定义扩展
 * version:2.0.4
 */

window.rootPath = (function (src) {
    src = document.scripts[document.scripts.length - 1].src;
    return src.substring(0, src.lastIndexOf("/") + 1);
})();

layui.config({
    base: rootPath + "lay-module/",
    version: true
}).extend({
    miniAdmin: "layuimini/miniAdmin", // layuimini后台扩展
    miniMenu: "layuimini/miniMenu", // layuimini菜单扩展
    miniTab: "layuimini/miniTab", // layuimini tab扩展
    miniTheme: "layuimini/miniTheme", // layuimini 主题扩展
    miniTongji: "layuimini/miniTongji", // layuimini 统计扩展
    step: 'step-lay/step', // 分步表单扩展
    treetable: 'treetable-lay/treetable', //table树形扩展
    tableSelect: 'tableSelect/tableSelect', // table选择扩展
    iconPickerFa: 'iconPicker/iconPickerFa', // fa图标选择扩展
    echarts: 'echarts/echarts', // echarts图表扩展
    echartsTheme: 'echarts/echartsTheme', // echarts图表主题扩展
    wangEditor: 'wangEditor/wangEditor', // wangEditor富文本扩展
    layarea: 'layarea/layarea', //  省市县区三级联动下拉选择器
    dragMove: 'dragMove/dragMove',// 图片放大器
    croppers: 'croppers/croppers',// 图片放大器
    cropper: 'cropper/cropper',// 图片放大器
    xmSelect: 'xm-select/xm-select', //select多选扩展
    dtree: 'dtree/dtree', //  树形扩展
    count: 'count/count',//数字滚动插件
    drawer: 'drawer/drawer',//抽屉组件
    soulTable: 'soulTable/soulTable',//表格插件
    tableChild: 'soulTable/tableChild',//子表
    soulTableSlim: 'soulTable/soulTable.slim',//表格插件
    tableChild: 'soulTable/tableChild',//子表
    tableMerge: 'soulTable/tableMerge',//合并表格
    tableFilter: 'soulTable/tableFilter',//表格过滤
    numinput: 'numinput/numinput',//数字验证
    excel: 'soulTable/excel',//数字验证
    selectN: 'selectN/selectN',//数字验证
    tinymce: 'tinymce/tinymce',//富文本编辑器
    selectInput: 'selectInput/selectInput',//富文本编辑器
    CardTable: 'cardTable/cardTable',//卡片表格
    transferTable: 'transferTable/transferTable',//穿梭表格
    LayerTool: 'JuCun/LayerTool',//弹窗tools
    RequestTool: 'JuCun/RequestTool',// 发送请求tools
    tag: 'TagTools/tag' // Tag组件
});