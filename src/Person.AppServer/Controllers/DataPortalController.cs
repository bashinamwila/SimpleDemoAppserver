using Csla;
using Microsoft.AspNetCore.Mvc;

namespace Person.AppServer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DataPortalController(ApplicationContext applicationContext)
    : Csla.Server.Hosts.HttpPortalController(applicationContext)
{
    [HttpGet]
    public string Get() => "DataPortal running...";
}
