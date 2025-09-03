using MediatR;

namespace Chat.Core.Application.Commands;
public record RequestStockCommand(string StockCode, string RequestedBy) : IRequest;
