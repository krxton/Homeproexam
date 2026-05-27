1. Gen new project :
        dotnet new webapi --use-controllers -o TodoApi 
        cd TodoApi 
        dotnet add package Microsoft.EntityFrameworkCore.InMemory 
        code -r .
        dotnet new webapi -n MySwaggerApi --framework net8.0 
2. เพิ่ม swagger :
        dotnet add package Swashbuckle.AspNetCore
3. Add program.cs ก่อนvar app = builder.Build(); :
        builder.Services.AddEndpointsApiExplorer(); 
        builder.Services.AddSwaggerGen();
4. เพิ่มโค้ดนี้ก่อน app.Run();
        if (app.Environment.IsDevelopment())
            {
                 app.UseSwagger();   // สร้างไฟล์ json สำหรับเก็บโครงสร้าง API
                 app.UseSwaggerUI(); // เปิดหน้าเว็บ UI ให้เรากดเล่นได้
             }

5. เมื่อทำการเขียนโค้ดเสร็จครบทุกข้อแล้ว ให้เช็คการยิงข้อมูล api ที่ 
        http://localhost:5034/swagger

6. เมื่อยิงข้อมูลแล้วให้เข้าไปเช็คว่าข้อมูลเข้า Database จริงหรือไม่ ด้วยการเข้าไปเช็คที่ DBeaver