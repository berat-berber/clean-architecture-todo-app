using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models;

public sealed record CreateTodoRequest(
    [property: Required] string Description);
