layui.use(['jquery', 'form', 'table', 'layer', 'upload', 'soulTable', 'RequestTool', 'LayerTool'], function () {
    var $ = layui.jquery,
        form = layui.form,
        layer = layui.layer,
        Table = layui.table,
        upload = layui.upload,
        soulTable = layui.soulTable,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool;

    //接受参数
    let TypeCode = layui.url().search.TypeCode;
    let Mac = layui.url().search.Mac;
    let SeriesNo = layui.url().search.SeriesNo;
    upload.render({
        elem: '#ID-upload-demo-drag',
        url: '/ImpExp/UploadExcel?TypeCode=' + TypeCode + '&Mac=' + Mac + '&SeriesNo=' + SeriesNo, // 实际使用时改成您自己的上传接口即可。
        accept: 'file', // 普通文件
        before: function (obj) {
            this.data = {
                TypeCode: "1"
            }
            layer.msg('上传中', { icon: 16, time: 0 });
        },
        done: function (res) {
            layer.closeAll();
            layer.msg('上传成功,请刷新页面');

        }
    });
});