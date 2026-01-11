using Dapper;
using top.carservices.Application.Abstractions.Data;
using top.carservices.Application.Common.Context;
using top.carservices.Application.Common.Response;
using top.carservices.Application.Features.CarsMtCarfrom;
using top.carservices.Domain.Entities;

namespace top.carservices.Infrastructure.Context;

public sealed class CarsMtCarcompContext : BaseContext<CarsMtCarcomp, decimal, SearchCarsMtCarcompResponse>, ICarsMtCarcompContext
{

    public CarsMtCarcompContext(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {

    }

    protected override string sqlInsert => @"INSERT INTO cars_mt_carfroms (id, name, order_by, create_date, user_create, update_date, user_update) VALUES(@Name, @OrderBy, current_date, @UserCreate, @UpdateDate, @UserUpdate);SELECT last_insert_rowid();";

    protected override string sqlUpdate => @"UPDATE cars_mt_carfroms SET name=@Name, order_by=@OrderBy, update_date=current_date, user_update=@UserUpdate WHERE id=@Id;";

    protected override string sqlDelete => "DELETE FROM cars_mt_carfroms WHERE id=@Id;";

    protected override string sqlSelect => "SELECT * FROM cars_mt_carfroms;";
    protected override string sqlSearch => @"SELECT * ,COUNT(*) OVER() AS total FROM cars_mt_carfroms;";

}
