using BusinessLogic.Interface;
using DTO.Label;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace OneView_API.Controllers
{
    /// <summary>
    /// Manages labels and their relationships with customers and context items.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LabelController : BaseApiController
    {
        private readonly ILabelService _labelService;
        private readonly ILogger<LabelController> _logger;

        public LabelController(ILabelService labelService, ILogger<LabelController> logger)
        {
            _labelService = labelService;
            _logger = logger;
        }

        // Vi samler al logging i en simpel helper for mere laesbar kode
        private IActionResult ServerError(Exception ex, string actionName)
        {
            _logger.LogError(ex, "[ERROR] {ActionName}: {Exception}", actionName, ex);
            return Problem(
                "Internal Server Error",
                ex.Message,
                StatusCodes.Status500InternalServerError
            );
        }

        [HttpGet("customer/{customerId}")]
        [SwaggerOperation(Summary = "Gets all labels related to a customer")]
        [SwaggerResponse(StatusCodes.Status200OK, "Success", typeof(List<LabelDTO>))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid customerId")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No labels found")]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Server error")]
        public async Task<IActionResult> GetAllLabelsByCustomerId(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return BadRequest("customerId is required.");

            try
            {
                var labels = await _labelService.GetAllLabelsByCustomerIdAsync(customerId);

                if (labels?.Any() != true)
                {
                    return Problem(
                        "No Labels Found",
                        $"No labels exist for customer ID '{customerId}'.",
                        StatusCodes.Status404NotFound
                    );
                }

                return Ok(labels);
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(GetAllLabelsByCustomerId));
            }
        }

        [HttpPost("customer/{customerId}")]
        [SwaggerOperation(
            Summary = "Adds a label to a customer",
            Description = "Links a label to the specified customer."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Label successfully added to customer")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid payload or customerId")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Label or customer not found")]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Server error")]
        public async Task<IActionResult> AddLabelToCustomer(
            string customerId,
            [FromBody] LabelDTO labelDto
        )
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return BadRequest("customerId is required.");

            if (labelDto == null)
                return Problem(
                    "Invalid Payload",
                    "Label DTO is required in body.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                var success = await _labelService.AddLabelToCustomerAsync(labelDto, customerId);

                return success
                    ? Ok(
                        new
                        {
                            Message = $"Label '{labelDto.Name}' is now assigned to customer {customerId}",
                        }
                    )
                    : Problem(
                        "Label Assignment Failed",
                        $"Could not assign label '{labelDto.Name}' to customer '{customerId}'. The label or customer may not exist.",
                        StatusCodes.Status404NotFound
                    );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(AddLabelToCustomer));
            }
        }

        [HttpDelete("customer/{customerId}")]
        [SwaggerOperation(
            Summary = "Removes a label from a customer",
            Description = "Detaches the label from the specified customer."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Label successfully removed from customer")]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid payload or customerId")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Label not assigned to this customer")]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Server error")]
        public async Task<IActionResult> RemoveLabelFromCustomer(
            string customerId,
            [FromBody] LabelDTO labelDto
        )
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return BadRequest("customerId is required.");

            if (labelDto == null)
                return Problem(
                    "Invalid Payload",
                    "Label DTO is required in body.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                var success = await _labelService.RemoveLabelFromCustomerAsync(
                    labelDto,
                    customerId
                );

                return success
                    ? Ok(
                        new
                        {
                            Message = $"Label '{labelDto.Name}' removed from customer {customerId}",
                        }
                    )
                    : Problem(
                        title: "Label Not Found",
                        detail: $"Label '{labelDto.Name}' is not associated with customer '{customerId}', or does not exist.",
                        statusCode: 404
                    );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(RemoveLabelFromCustomer));
            }
        }

        [HttpGet("context/{contextId}")]
        [SwaggerOperation(Summary = "Gets all labels applied to a context item")]
        [SwaggerResponse(StatusCodes.Status200OK, "Success", typeof(List<LabelDTO>))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid contextId")]
        [SwaggerResponse(StatusCodes.Status404NotFound, "No labels found")]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Server error")]
        public async Task<IActionResult> GetAllLabelsByContextId(int contextId)
        {
            try
            {
                var labels = await _labelService.GetAllLabelsByContextIdAsync(contextId);

                if (labels?.Any() != true)
                {
                    return Problem(
                        "No Labels Found",
                        $"No labels are applied to context ID '{contextId}'.",
                        StatusCodes.Status404NotFound
                    );
                }

                return Ok(labels);
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(GetAllLabelsByContextId));
            }
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Creates a new label")]
        public async Task<IActionResult> CreateNewLabel([FromBody] LabelDTO labelDto)
        {
            if (labelDto == null || string.IsNullOrWhiteSpace(labelDto.Name))
                return Problem(
                    "Invalid Input",
                    "Name is required.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                bool created = await _labelService.CreateNewLabelAsync(labelDto);

                return created
                    ? Ok(new { Message = $"Label '{labelDto.Name}' created successfully." })
                    : Problem(
                        "Creation Failed",
                        "Could not create label.",
                        StatusCodes.Status400BadRequest
                    );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(CreateNewLabel));
            }
        }

        // Man kan kun benytte en enkelt [FromBody], derfor samler vi de to DTO'er i denne wrapper
        public class LabelUpdateWrapper
        {
            public required LabelDTO Original { get; set; }
            public required LabelDTO New { get; set; }
        }

        [HttpPut]
        [SwaggerOperation(
            Summary = "Updates label master data",
            Description = "Request Body must match: { \"original\": {..}, \"new\": {..} }"
        )]
        public async Task<IActionResult> UpdateLabelData([FromBody] LabelUpdateWrapper wrapper)
        {
            if (wrapper?.Original == null || wrapper?.New == null)
                return Problem(
                    "Invalid Payload",
                    "Both original and new label are required.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                bool updated = await _labelService.UpdateLabelAsync(wrapper.Original, wrapper.New);
                return updated ? Ok(true) : Problem(
                    "Label Not Found",
                    "The label to update could not be found or updated.",
                    StatusCodes.Status404NotFound
                );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(UpdateLabelData));
            }
        }

        [HttpPost("context/{contextId}")]
        [SwaggerOperation(Summary = "Adds a label to a context item")]
        public async Task<IActionResult> AddLabelRelation(
            [FromBody] LabelDTO labelDto,
            int contextId
        )
        {
            if (labelDto == null)
                return Problem(
                    "Invalid Payload",
                    "Label DTO required.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                bool added = await _labelService.AddLabelRelationAsync(labelDto, contextId);
                return added ? Ok() : Problem(
                    "Label Relation Not Found",
                    "Could not add label relation because the label or context item was not found.",
                    StatusCodes.Status404NotFound
                );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(AddLabelRelation));
            }
        }

        [HttpDelete("context/{contextId}")]
        [SwaggerOperation(Summary = "Removes a label from a context item")]
        public async Task<IActionResult> RemoveLabelRelation(
            [FromBody] LabelDTO labelDto,
            int contextId
        )
        {
            if (labelDto == null)
                return Problem(
                    "Invalid Payload",
                    "Label DTO required.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                bool removed = await _labelService.RemoveLabelRelationAsync(labelDto, contextId);
                return removed
                    ? Ok()
                    : Problem(
                        "Label Relation Not Found",
                        $"No label relation found for context item with ID '{contextId}'.",
                        StatusCodes.Status404NotFound
                    );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(RemoveLabelRelation));
            }
        }

        [HttpDelete]
        [SwaggerOperation(Summary = "Deletes a label and all its relations")]
        public async Task<IActionResult> DeleteLabel([FromBody] LabelDTO labelDto)
        {
            if (labelDto == null)
                return Problem(
                    "Invalid Payload",
                    "Label DTO required.",
                    StatusCodes.Status400BadRequest
                );

            try
            {
                bool deleted = await _labelService.DeleteLabelAsync(labelDto);
                return deleted ? Ok() : Problem(
                    "Label Not Found",
                    "The label could not be deleted because it does not exist or has already been removed.",
                    StatusCodes.Status404NotFound
                );
            }
            catch (Exception ex)
            {
                return ServerError(ex, nameof(DeleteLabel));
            }
        }
    }
}


