using FastEndpoints;
using FluentValidation;

namespace CoBuildAPI.Endpoints.Projects.Post.DTOs;

public class PostProjectRequest
{
	public string? Name { get; set; }
}

sealed class PostProjectRequestValidator : Validator<PostProjectRequest>
{
	public PostProjectRequestValidator()
	{
		RuleFor(request => request.Name).NotEmpty().WithMessage("name is required");
	}
}
