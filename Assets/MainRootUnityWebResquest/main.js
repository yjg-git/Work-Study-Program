var express = require("express");
var path = require("path");
var app = express();
app.listen(6080);
app.use("/",express.static(path.join(process.cwd(),"www_root")));

app.get("/uploadData",function(req,res) {
    console.log(req.query);
    res.send("收到了信息！");
});
var fs=require("fs");
app.put("/UploadFile",function(req,res){
    var fd=fs.openSync("./UpLoad/DownAudio.mp3","w");
    req.on("data",function(data){
        fs.write(fd,data,0,data.length,function(){});
    });

    req.on("end",function(){
        res.send("上传成功！");
        fs.close(fd,function(){});
    })
});