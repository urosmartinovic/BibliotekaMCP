using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Knjige
{
    public record PretraziKnjigeQuery(string Pojam) : IRequest<List<Knjiga>>;

    public class PretraziKnjigeHandler : IRequestHandler<PretraziKnjigeQuery, List<Knjiga>>
    {

        private readonly IBibliotekaContext _context;
        public PretraziKnjigeHandler(IBibliotekaContext context)
        {

            _context = context;
        }

        public async Task<List<Knjiga>> Handle(PretraziKnjigeQuery request,CancellationToken cancellationToken)
        {
            var pojam = request.Pojam.ToLower();
            return await _context.Knjige
                .Where(k => k.Naslov.ToLower().Contains(pojam) || k.Autor.ToLower().Contains(pojam))
                .ToListAsync(cancellationToken);


        }

    }

}
