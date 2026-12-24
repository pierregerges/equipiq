using EquipIQ.Api.ViewModels;
using EquipIQ.Application.WorkOrders;
using EquipIQ.Application.WorkOrders.ChangeWorkOrderStatus;
using EquipIQ.Application.WorkOrders.CreateWorkOrder;
using EquipIQ.Application.WorkOrders.DeleteWorkOrder;
using EquipIQ.Application.WorkOrders.GetWorkOrderById;
using EquipIQ.Application.WorkOrders.GetWorkOrders;
using EquipIQ.Application.WorkOrders.UpdateWorkOrder;
using EquipIQ.Core.Common;

using Mediator;

using Microsoft.AspNetCore.Mvc;

namespace EquipIQ.Api.Controllers;

/// <summary>Thin controller: turns HTTP requests into commands and queries, and sends them.</summary>
[ApiController]
[Route("api/work-orders")]
public sealed class WorkOrdersController(IMediator mediator) : ControllerBase
{
    // TEMPORARY: until real sign-in arrives in Phase 2, every work order is attributed to this name.
    private const string PlaceholderUser = "local-dev-user";

    [HttpGet]
    [ProducesResponseType<PagedResult<WorkOrderDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<WorkOrderDto>>> GetAll(
        [FromQuery] GetWorkOrdersQuery query,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(query, cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<WorkOrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderDto>> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetWorkOrderByIdQuery(id), cancellationToken));

    [HttpPost]
    [ProducesResponseType<WorkOrderDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkOrderDto>> Create(
        WorkOrderDetailsViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var command = new CreateWorkOrderCommand(
            viewModel.Title,
            viewModel.Description,
            viewModel.EquipmentName,
            viewModel.Priority,
            PlaceholderUser);

        var created = await mediator.Send(command, cancellationToken);

        // 201 Created, plus a Location header pointing at the new work order.
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<WorkOrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderDto>> Update(
        Guid id,
        WorkOrderDetailsViewModel viewModel,
        CancellationToken cancellationToken)
    {
        var command = new UpdateWorkOrderCommand(
            id,
            viewModel.Title,
            viewModel.Description,
            viewModel.EquipmentName,
            viewModel.Priority);

        return Ok(await mediator.Send(command, cancellationToken));
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType<WorkOrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderDto>> ChangeStatus(
        Guid id,
        ChangeWorkOrderStatusViewModel viewModel,
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new ChangeWorkOrderStatusCommand(id, viewModel.Status), cancellationToken));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteWorkOrderCommand(id), cancellationToken);
        return NoContent();
    }
}