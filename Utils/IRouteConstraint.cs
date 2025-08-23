using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ETicaret{
    class MyCustomConstraint : IRouteConstraint{
        private Regex _regex;

        public MyCustomConstraint (){
            _regex = new Regex(@"^[A-Za-z0-9_]*$",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase,
            TimeSpan.FromMilliseconds(100));

        }

        public bool Match(HttpContext httpContext, IRouter route, string routeKey,  RouteValueDictionary values, RouteDirection routeDirection){

            if(values.TryGetValue(routeKey, out object value)){
                var parameterValueString = Convert.ToString(value, CultureInfo.InvariantCulture);
                if(parameterValueString == null){
                    return false;
                }
                return _regex.IsMatch(parameterValueString);
            }

            return false;
        }
    }
}