using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Knjige
{
    public record VratiSveKnjigeQuery() : IRequest<List<Knjiga>>;
    
    public class VratiSveKnjigeHandler : IRequestHandler<VratiSveKnjigeQuery, List<Knjiga>>
    {
        private readonly IBibliotekaContext _context;

        public VratiSveKnjigeHandler(IBibliotekaContext context)
        {
            _context = context;
        }

        public async Task<List<Knjiga>> Handle(VratiSveKnjigeQuery request,CancellationToken cancellationToken)
        {
            return await _context.Knjige.ToListAsync(cancellationToken);
        }

    }


    
}
