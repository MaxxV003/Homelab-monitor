using Backend.Models;
using Backend.Data;
using Backend.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<DB>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}
app.UseHttpsRedirection();

app.MapGet("/url/{id}", (int id, DB db) =>
{
  var URL = db.URLs.Find(id);
  if (URL is null)
  {
    return Results.NotFound();
  }
  return Results.Ok(URL);
});

app.MapGet("/urls", (DB db) =>
{
  var urls = db.URLs.ToList();
  return Results.Ok(urls);
});

app.MapPut("/url/{id}", (int id, UpdateUrlDto new_link, DB db) =>
{
  var URL = db.URLs.Find(id);
  if (URL is null)
  {
    return Results.NotFound();
  }
  URL.Url = new_link.NewUrl;
  db.SaveChanges();
  return Results.Ok();
});

app.MapPost("/url", (URL url_info, DB db) =>
{
  db.URLs.Add(url_info);
  db.SaveChanges();
  return Results.Created();
  // TODO: Checken hoe data validation werkt binnen classes zodat non null fields daadwerkelijk ook niet null worden.
});

app.MapDelete("/url/{id}", (int id, DB db) =>
{
  var url = db.URLs.Find(id);

  if (url is null)
  {
    return Results.NotFound();
  }
  db.URLs.Remove(url);
  db.SaveChanges();
  return Results.NoContent();
});

app.Run();
