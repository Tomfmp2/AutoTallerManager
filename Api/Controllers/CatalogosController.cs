using Application.Features.Catalogs.Queries;
using Application.Features.Catalogs.Queries.GetServiceTypes;
using Application.Features.Catalogs.Queries.GetVehicleCatalogs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>Listas para los formularios.</summary>
[Route("api/catalogos")]
[Authorize]
public class CatalogosController(ISender sender) : ApiController(sender)
{
    [HttpGet("servicios")]
    public Task<List<ServiceTypeDto>> Servicios() => Sender.Send(new GetServiceTypesQuery());

    /// <summary>Marcas, modelos y colores.</summary>
    [HttpGet("vehiculos")]
    public Task<ActionResult<VehicleCatalogsDto>> Vehiculos() => Send(new GetVehicleCatalogsQuery());

    [HttpGet("metodos-pago")]
    public Task<List<OptionDto>> MetodosPago() => Sender.Send(new GetPaymentMethodsQuery());

    [HttpGet("categorias-repuesto")]
    public Task<List<OptionDto>> CategoriasRepuesto() => Sender.Send(new GetPartCategoriesQuery());

    [HttpGet("especialidades")]
    public Task<List<OptionDto>> Especialidades() => Sender.Send(new GetSpecialtiesQuery());
}
