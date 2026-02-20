using Microsoft.AspNetCore.Mvc;
using NPOI.XWPF.UserModel;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/replace-text", async (IFormFile file, [FromForm] string oldTexts,
                                    [FromForm] string newTexts) =>
{
    var oldList = oldTexts.Split(',').ToList();
    var newList = newTexts.Split(',').ToList();

    if (oldList.Count != newList.Count)
        return Results.BadRequest("Cantidad de campos a modificar diferentes");

    try
    {
        using var inputStream = file.OpenReadStream();
        using var outputStream = new MemoryStream();
        using var document = new XWPFDocument(inputStream);

        foreach (var paragraph in document.Paragraphs)
        {
            foreach (var oldStr in oldList)
            {
                if (paragraph.ParagraphText.Contains(oldStr))
                    paragraph.ReplaceText(oldStr, newList[oldList.IndexOf(oldStr)]);
            }
        }

        document.Write(outputStream);
        outputStream.Position = 0;

        return Results.File(outputStream,
            contentType: "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            fileDownloadName: "output.docx");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.DisableAntiforgery()
.WithOpenApi();

app.Run();