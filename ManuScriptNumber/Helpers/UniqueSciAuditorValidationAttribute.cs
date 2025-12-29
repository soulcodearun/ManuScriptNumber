
using ManuScriptNumber.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace ManuScriptNumber.Helpers// 👈 change to match your actual namespace
{
    public class UniqueSciAuditorValidationAttribute : ValidationAttribute
    {
        private readonly string _mainAuthorProperty;
        private readonly string _authorsListProperty;
        private readonly string _selectedAuthorsProperty;

        public UniqueSciAuditorValidationAttribute(string mainAuthorProperty, string authorsListProperty, string selectedAuthorsProperty)
        {
            _mainAuthorProperty = mainAuthorProperty;
            _authorsListProperty = authorsListProperty;
            _selectedAuthorsProperty = selectedAuthorsProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var sciAuditor = value?.ToString();
            var mainAuthorProp = validationContext.ObjectType.GetProperty(_mainAuthorProperty);
            var authorsListProp = validationContext.ObjectType.GetProperty(_authorsListProperty);
            var selectedAuthorsProp = validationContext.ObjectType.GetProperty(_selectedAuthorsProperty);

            var mainAuthor = mainAuthorProp?.GetValue(validationContext.ObjectInstance)?.ToString();
            var authorsList = authorsListProp?.GetValue(validationContext.ObjectInstance) as List<SelectListItem>;
            var selectedAuthors = selectedAuthorsProp?.GetValue(validationContext.ObjectInstance) as IEnumerable<string>;

            if (string.IsNullOrEmpty(sciAuditor))
                return ValidationResult.Success;

            if (sciAuditor == mainAuthor)
                return new ValidationResult("Scientific Auditor cannot be the same as Main Author.");

            if (authorsList != null && authorsList.Any(a => a.Value == sciAuditor))
                return new ValidationResult("Scientific Auditor cannot be one of the listed Authors.");
            //  Check if present in author list
            if (selectedAuthors != null && selectedAuthors.Contains(sciAuditor))
                return new ValidationResult("Scientific Auditor cannot be listed as a Co-Author.");

            return ValidationResult.Success;
        }
    }
}

