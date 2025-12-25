function AlterTips(val) {
    switch (val) {
        case "Canlders":
            return '点击日期,可以新建提醒事项 </br> 点击事项,可以查看详情 </br>   <div><div style="background-color:#0000FF;width:50px;height:20px">疫苗事件</div></div>  </br> ';
            break;
        case "Vaccine":
            return '先选择宠物,即可查看注射疫苗记录 </br> 点击按钮 注射疫苗 即可选择疫苗进行注射';
            break;
        case "TimesCard":
            return '使用一次,获得的对应积分';
            break;
        case 4:
            return '<span class="layui-badge layui-bg-green">医疗</span>';
            break;
        case 5:
            return '<span class="layui-badge layui-bg-green">疫苗</span>';
            break;
        case 6:
            return '<span class="layui-badge layui-bg-green">充值</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
}