using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using Shared.Util.Result;
using Shared.Util.Controller;
using TheatricalPlayersRefactoringKata.Application.Query;
using TheatricalPlayersRefactoringKata.Application.Play.Command;

namespace TheatricalPlayersRefactoringKata.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class Plays : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("addPlay")]

        public async Task<IActionResult> RegisterPlays([FromBody] InsertPlay.InsertPlayQuery command)
        {
            var result = await Mediator.Send(command);
            return RestResult.CreateHttpResponse(result);
        }
    }
    
    public class Performance : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("addPerformance")]

        public async Task<IActionResult> RegisterPerformance([FromBody] InsertPerformance.InsertPerformanceQuery command)
        {
            var result = await Mediator.Send(command);
            return RestResult.CreateHttpResponse(result);
        }
    }

    public class Gender : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("addGender")]

        public async Task<IActionResult> RegisterGender([FromBody] InsertGender.InsertGenderQuery command)
        {
            var result = await Mediator.Send(command);
            return RestResult.CreateHttpResponse(result);
        }
    } 
    
    public class Customer : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("addCustomer")]

        public async Task<IActionResult> RegisterCustomer([FromForm] InsertCustomer.InsertCustomerQuery command)
        {
            var result = await Mediator.Send(command);
            return RestResult.CreateHttpResponse(result);
        }
    }    
    
    public class StatemantXML : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("statemantAtXML")]

        public async Task<IActionResult> statemantAtXML([FromBody] StatemantAtXML.StatementAtXMLQuery command)
        {
            var result = await Mediator.Send(command);
            return RestResult.CreateHttpResponse(result);
        }
    }    
    
    public class StatementPrinter : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("statementAtPrinter")]

        public async Task<IActionResult> statementAtPrinter([FromBody] StatemantAtPrinter.StatementAtPrinterQuery command)
        {
            var result = await Mediator.Send(command);
            return RestResult.CreateHttpResponse(result);
        }
    } 
    
    public class ListPlays : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        [Route("list")]

        public async Task<IActionResult> List([FromQuery] List.ListPlaysQuery query)
        {
            var result = await Mediator.Send(query);
            return RestResult.CreateHttpResponse(result);
        }
    }
}
