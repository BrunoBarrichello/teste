using Microsoft.EntityFrameworkCore;
using PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using TID_WEB.Domain.Models.Request;
using TID_WEB.Domain.Models.Response;

namespace PortalSolicitacaoOrcamentos.Infrastructure.Repositories
{
    public abstract class Repository<E, K, C>(C context) : IRepository<E, K>
        where E : class
        where K : ITuple
        where C : DbContext
    {
        protected readonly C _context = context;

        public virtual async Task Add(E entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task Add(E entity, bool saveChanges)
        {
            await _context.AddAsync(entity);
            if (saveChanges)
                await _context.SaveChangesAsync();
        }

        public virtual async Task AddRange(List<E> entityList)
        {
            _context.AddRange(entityList);
            await _context.SaveChangesAsync();
        }
        public virtual async Task AddRange(List<E> entityList, bool saveChanges)
        {
            _context.AddRange(entityList);
            if (saveChanges)
                await _context.SaveChangesAsync();
        }

        public virtual async Task Delete(E entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteRange(List<E> entityList)
        {
            _context.RemoveRange(entityList);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteRange(Expression<Func<E, bool>> condition)
        {
            _context.RemoveRange(_context.Set<E>()
                .Where(condition));
            await _context.SaveChangesAsync();
        }

        public virtual async Task Update(E entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateRange(List<E> entityList)
        {
            _context.UpdateRange(entityList);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateRange(List<E> entityList, bool saveChanges)
        {
            _context.UpdateRange(entityList);
            if (saveChanges)
                await _context.SaveChangesAsync();
        }

        public virtual async Task<E?> Get(K key)
        {
            object[] keys = new object[key.Length];

            for (int i = 0; i < key.Length; i++)
            {
                keys[i] = key[i] ?? 0;
            }

            return await _context.FindAsync<E>(keys);
        }

        public virtual async Task<E?> Get(Expression<Func<E, bool>>? condition = null)
        {
            IQueryable<E> query = _context.Set<E>().AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            return await query.AsNoTracking().FirstOrDefaultAsync();
        }

        public virtual async Task<E?> Get<TResult>(Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false)
        {
            IQueryable<E> query = _context.Set<E>().AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            if (order is not null)
            {
                if (desc)
                    query = query.OrderByDescending(order);
                else
                    query = query.OrderBy(order);
            }

            return await query.FirstOrDefaultAsync();
        }

        public virtual async Task<List<E>> GetList(Expression<Func<E, bool>>? condition = null)
        {
            IQueryable<E> query = _context.Set<E>().AsQueryable();

            if (condition is not null)
                query = query
                    .Where(condition);

            return await query
                .AsNoTracking()
                .ToListAsync();
        }

        public virtual async Task<List<E>> GetList<TResult>(Expression<Func<E, bool>> condition, Expression<Func<E, TResult>> selector)
        {
            return await GetList(condition, selector);
        }

        public virtual async Task<List<E>> GetList<TResult>(Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false)
        {
            IQueryable<E> query = _context.Set<E>().AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            if (order is not null)
            {
                if (desc)
                    query = query.OrderByDescending(order);
                else
                    query = query.OrderBy(order);
            }

            return await query
                .AsNoTracking()
                .ToListAsync();
        }

        public virtual async Task<TResult?> GetField<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null)
        {
            return await GetField(selector, condition, null, false);
        }

        public virtual async Task<TResult?> GetField<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false)
        {
            var query = _context.Set<E>()
                .AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            if (order is not null)
            {
                if (desc)
                    query = query.OrderByDescending(order);
                else
                    query = query.OrderBy(order);
            }

            return await query
                .Select(selector)
                .FirstOrDefaultAsync();
        }

        public virtual TResult? GetFieldSync<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>> condition)
        {
            return _context
                    .Set<E>()
                    .Where(condition)
                    .Select(selector)
                    .FirstOrDefault();
        }

        public virtual async Task<List<TResult>> GetFieldList<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null)
        {
            return await GetFieldList(selector, condition, null, false);
        }

        public virtual async Task<List<TResult>> GetFieldList<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false)
        {
            var query = _context.Set<E>()
                .AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            if (order is not null)
            {
                if (desc)
                    query = query.OrderByDescending(order);
                else
                    query = query.OrderBy(order);
            }

            return await query
                .Select(selector)
                .ToListAsync();
        }

        public async Task<int> Count(Expression<Func<E, bool>> condition)
        {
            return await _context.Set<E>().CountAsync(condition);
        }


        public async Task<bool> Any(Expression<Func<E, bool>> condition)
        {
            return await _context.Set<E>().AnyAsync(condition);
        }

        private async Task<TResult?> InternalMax<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null)
        {
            var query = _context.Set<E>().AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            return await query
                .MaxAsync(selector);
        }

        public async Task<TResult> Max<TResult>(Expression<Func<E, TResult?>> selector, Expression<Func<E, bool>>? condition = null)
            where TResult : struct
        {
            return await InternalMax(selector, condition) ?? default;
        }

        public async Task<TResult?> Max<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null)
            where TResult : class
        {
            return await InternalMax(selector, condition) ?? default;
        }
        public Task<int> SaveChanges()
        {
            return _context.SaveChangesAsync();
        }

        public async Task Delete(E entity, bool saveChanges)
        {
            _context.Remove(entity);
            if (saveChanges)
                await _context.SaveChangesAsync();
        }

        public async Task DeleteRange(Expression<Func<E, bool>> condition, bool saveChanges)
        {
            _context.RemoveRange(_context.Set<E>().Where(condition));
            if (saveChanges)
                await _context.SaveChangesAsync();
        }

        public Task<decimal> Sum(Expression<Func<E, decimal>> selector, Expression<Func<E, bool>>? condition = null)
        {
            var query = _context.Set<E>().AsQueryable();

            if (condition is not null)
                query = query.Where(condition);

            return query
                .SumAsync(selector);
        }

        public async Task Update(E entity, bool saveChanges)
        {
            _context.Update(entity);
            if (saveChanges)
                await _context.SaveChangesAsync();
        }

        public async Task<PaginacaoResponse<TResult>> GetListPaginada<TResult>(IQueryable<TResult> queryable, PaginacaoRequest paginacaoRequest)
        {
            (queryable, int quantidadeRegistros, int numeroPagina) = await GetPaginacaoQuery(queryable, paginacaoRequest);

            return new PaginacaoResponse<TResult>()
            {
                TotalRegistros = quantidadeRegistros,
                NumeroPagina = numeroPagina,
                Registros = await queryable.ToListAsync()
            };
        }

        public async Task<(IQueryable<TResult> query, int quantidadeRegistros, int numeroPagina)> GetPaginacaoQuery<TResult>(IQueryable<TResult> queryable, PaginacaoRequest paginacaoRequest)
        {
            queryable = GetPaginacaoQueryTratada(queryable, paginacaoRequest);

            int quantidadeRegistros = await queryable.CountAsync();

            (IQueryable<TResult> query, int numeroPagina) = GetPaginacaoQueryPaginada(queryable, paginacaoRequest, quantidadeRegistros);

            return (query, quantidadeRegistros, numeroPagina);
        }

        private IQueryable<TResult> GetPaginacaoQueryTratada<TResult>(IQueryable<TResult> queryable, PaginacaoRequest paginacaoRequest)
        {
            Type tipoRetorno = typeof(TResult);
            if ((paginacaoRequest.Filtros?.Count ?? 0) > 0)
            {
                ParameterExpression parametroExpressao = Expression.Parameter(tipoRetorno, "x");
                Expression? expressaoCompleta = null;
                foreach (IGrouping<string?, FiltroPaginacaoRequest> filtrosAgrupados in paginacaoRequest.Filtros!.GroupBy(x => x.OperadorLogico))
                {
                    Expression? expressaoPorOperador = null;
                    foreach (FiltroPaginacaoRequest filtro in filtrosAgrupados)
                    {
                        if (filtro.NomeCampo is null)
                            continue;

                        PropertyInfo? propriedade = tipoRetorno.GetProperty(filtro.NomeCampo);
                        if (propriedade is null || propriedade.GetCustomAttribute<NotMappedAttribute>() is not null)
                        {
                            continue;
                        }

                        Type tipoPropriedade = propriedade.PropertyType;
                        JsonTypeInfo jsonTypeInfo = JsonTypeInfo.CreateJsonTypeInfo(tipoPropriedade, new()
                        {
                            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
                        });
                        JsonElement? elementoValor = filtro.Valor;
                        if (elementoValor is null)
                            continue;

                        object? valor = JsonSerializer.Deserialize(elementoValor.Value, jsonTypeInfo);

                        object? segundoValor = null;
                        if (filtro.SegundoValor is not null)
                        {
                            segundoValor = JsonSerializer.Deserialize(filtro.SegundoValor.Value, jsonTypeInfo);
                        }
                        Expression expressao = Expression.Property(parametroExpressao, propriedade);
                        if (filtro.Operacao == "contem" && valor is string valorString)
                        {
                            valor = $"%{valorString.Replace(" ", "%")}%";
                        }
                        ConstantExpression constante = Expression.Constant(valor, tipoPropriedade);

                        MethodInfo likeMethod = typeof(DbFunctionsExtensions).GetMethod(
                           nameof(DbFunctionsExtensions.Like),
                           [typeof(DbFunctions), typeof(string), typeof(string)]
                        )!;

                        Expression? comparacao = filtro.Operacao switch
                        {
                            "contem" => Expression.Call(null, likeMethod, Expression.Property(null, typeof(EF), nameof(EF.Functions)), expressao, constante),
                            "comecaCom" => Expression.Call(expressao, typeof(string).GetMethod("StartsWith", [typeof(string)])!, constante),
                            "terminaCom" => Expression.Call(expressao, typeof(string).GetMethod("EndsWith", [typeof(string)])!, constante),
                            "igual" => segundoValor is not null
                                ? Expression.Or(Expression.Equal(expressao, constante), Expression.Equal(expressao, Expression.Constant(segundoValor, tipoPropriedade)))
                                : Expression.Equal(expressao, constante),
                            "maior" => Expression.GreaterThan(expressao, constante),
                            "maiorIgual" => Expression.GreaterThanOrEqual(expressao, constante),
                            "menor" => Expression.LessThan(expressao, constante),
                            "menorIgual" => Expression.LessThanOrEqual(expressao, constante),
                            "diferente" => Expression.NotEqual(expressao, constante),
                            "entre" => Expression.AndAlso(Expression.GreaterThanOrEqual(expressao, constante), Expression.LessThanOrEqual(expressao, Expression.Constant(segundoValor, tipoPropriedade))),
                            _ => null
                        };
                        if (comparacao is null)
                            continue;

                        expressaoPorOperador = expressaoPorOperador is null
                            ? comparacao
                            : filtrosAgrupados.Key == "e"
                                ? Expression.AndAlso(expressaoPorOperador, comparacao)
                                : Expression.OrElse(expressaoPorOperador, comparacao);
                    }

                    if (expressaoPorOperador is not null)
                    {
                        expressaoCompleta = expressaoCompleta is null
                            ? expressaoPorOperador
                            : Expression.AndAlso(expressaoCompleta, expressaoPorOperador);
                    }
                }

                if (expressaoCompleta is not null)
                {
                    LambdaExpression lambda = Expression.Lambda<Func<TResult, bool>>(expressaoCompleta, parametroExpressao);

                    const string nomeMetodoBusca = "Where";
                    queryable = (IQueryable<TResult>)(typeof(Queryable)).GetMethods().First(
                        method => method.Name == nomeMetodoBusca
                                && method.IsGenericMethodDefinition
                                && method.GetGenericArguments().Length == 1
                                && method.GetParameters().Length == 2)
                                .MakeGenericMethod(tipoRetorno)
                                .Invoke(null, [queryable, lambda])!;
                }
            }

            if ((paginacaoRequest.Ordenacoes?.Count ?? 0) > 0)
            {
                bool ordenado = false;
                foreach (OrdenacaoPaginacaoRequest ordenacao in paginacaoRequest.Ordenacoes!)
                {
                    PropertyInfo? propriedade = tipoRetorno.GetProperty(ordenacao.NomeCampo);
                    if (propriedade is null)
                    {
                        continue;
                    }
                    ParameterExpression parametroExpressao = Expression.Parameter(tipoRetorno, "x");
                    Expression expressao = parametroExpressao;
                    Type tipoDelegate = typeof(Func<,>).MakeGenericType(tipoRetorno, propriedade.PropertyType);
                    expressao = Expression.Property(expressao, propriedade);
                    LambdaExpression lambda = Expression.Lambda(tipoDelegate, expressao, parametroExpressao);

                    string nomeMetodo = $"{(ordenado ? "Then" : "Order")}By{(ordenacao.Ordenacao.Equals("desc", StringComparison.InvariantCultureIgnoreCase) ? "Descending" : "")}";

                    queryable = (IQueryable<TResult>)(typeof(Queryable)).GetMethods().Single(
                                        method => method.Name == nomeMetodo
                                                && method.IsGenericMethodDefinition
                                                && method.GetGenericArguments().Length == 2
                                                && method.GetParameters().Length == 2)
                                        .MakeGenericMethod(tipoRetorno, propriedade.PropertyType)
                                        .Invoke(null, [queryable, lambda])!;
                    ordenado = true;
                }
            }

            return queryable;
        }

        private (IQueryable<TResult> query, int numeroPagina) GetPaginacaoQueryPaginada<TResult>(IQueryable<TResult> queryable, PaginacaoRequest paginacaoRequest, int quantidadeRegistros)
        {
            int numeroPagina = paginacaoRequest.NumeroPagina;
            int registrosPular = paginacaoRequest.TamanhoPagina * (numeroPagina - 1);
            if (registrosPular > quantidadeRegistros)
            {
                registrosPular = quantidadeRegistros - paginacaoRequest.TamanhoPagina;
                if (registrosPular < 0)
                {
                    numeroPagina = 1;
                    registrosPular = 0;
                }
                else
                {
                    numeroPagina = ((int)Math.Floor((decimal)quantidadeRegistros / (decimal)paginacaoRequest.TamanhoPagina)) + 1;
                    registrosPular = paginacaoRequest.TamanhoPagina * (numeroPagina - 1);
                }
            }

            return (queryable.Skip(registrosPular)
                                 .Take(paginacaoRequest.TamanhoPagina), numeroPagina);
        }

    }
}
