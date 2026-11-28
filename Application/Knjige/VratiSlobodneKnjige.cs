using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Knjige
{
    public record VratiSlobodneKnjigeQuery(string? Oblast) : IRequest<List<Knjiga>>;

    public class VratiSlobodneKnjigeHandler : IRequestHandler<VratiSlobodneKnjigeQuery, List<Knjiga>>
    {
        private readonly IBibliotekaContext _context;

        public VratiSlobodneKnjigeHandler(IBibliotekaContext context)
        {
            _context = context;
        }

        public async Task<List<Knjiga>> Handle(VratiSlobodneKnjigeQuery request,CancellationToken cancellationToken)
        {

            var query = _context.Knjige.Where(k => k.dostupnoPrimeraka > 0);

            if (!string.IsNullOrWhiteSpace(request.Oblast))
            {
                query = query.Where(k=>k.Oblast.ToLower().Contains(request.Oblast.ToLower()));
            }
            return await query.ToListAsync();
        }



    }



}
