using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models;

public sealed record UpdateTodoRequest(
    [property: Required] string Description);
