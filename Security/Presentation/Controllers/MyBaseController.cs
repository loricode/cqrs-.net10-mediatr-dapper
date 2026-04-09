using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;
public abstract class BaseController(IMediator mediator) : ControllerBase
{
    protected IMediator Mediator => mediator;
}