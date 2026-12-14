using Application.Models.Abstractions.Interfaces;

namespace Infrastructure.Models;

public record DefaultLoadGraphResult(short?[,] Matrix, ushort VertexCount) : ILoadGraphResult;