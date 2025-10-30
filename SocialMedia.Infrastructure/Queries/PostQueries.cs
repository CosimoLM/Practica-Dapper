using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        public static string PostQuerySqlServer = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
        public static string PostQueryMySQl = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        LIMIT @Limit
                    ";
        public static string PostComentadosUsuariosActivos = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComentarios
                    FROM Post p
                    JOIN Comment c ON p.Id = c.PostId
                    JOIN User u ON c.UserId = u.Id
                    WHERE u.IsActive = 1        
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComentarios DESC;            
                    ";
        // Usuarios que nunca han comentado
        public static string UsuariosSinComentarios = @"
                SELECT u.FirstName, u.LastName, u.Email
                FROM [User] u
                LEFT JOIN Comment c ON u.Id = c.UserId
                WHERE c.Id IS NULL;
                ";

        // Comentarios realizados 3 meses atrás por usuarios mayores de 25 años
        public static string ComentariosRecientesUsuariosMayores = @"
                SELECT c.Id AS IdComment,
                       c.Description AS CommentDescription,
                       u.FirstName, u.LastName,
                       DATEDIFF(YEAR, u.BirthDate, GETDATE()) AS Edad
                FROM Comment c
                INNER JOIN [User] u ON c.UserId = u.Id
                WHERE c.CommentDate >= DATEADD(MONTH, -3, GETDATE())
                  AND DATEDIFF(YEAR, u.BirthDate, GETDATE()) > 25;
                ";

        // Posts sin comentarios de usuarios activos
        public static string PostsSinComentariosDeUsuariosActivos = @"
                SELECT p.Id AS IdPost,
                       p.Description AS PostDescription,
                       p.Date AS PostDate
                FROM Post p
                LEFT JOIN Comment c ON p.Id = c.PostId
                LEFT JOIN [User] u ON c.UserId = u.Id
                WHERE c.Id IS NULL OR u.IsActive = 0;
                ";

        // Usuarios que han comentado en posts de diferentes usuarios
        public static string UsuariosConDiversidadDeComentarios = @"
                SELECT u.FirstName, u.LastName,
                       COUNT(DISTINCT p.UserId) AS UsuariosDiferentes
                FROM Comment c
                INNER JOIN [User] u ON c.UserId = u.Id
                INNER JOIN Post p ON c.PostId = p.Id
                GROUP BY u.FirstName, u.LastName
                HAVING COUNT(DISTINCT p.UserId) >= 3;
                ";

        // Posts con comentarios de usuarios menores de edad
        public static string PostsConComentariosDeMenores = @"
                SELECT p.Id AS IdPost,
                       p.Description AS PostDescription,
                       COUNT(c.Id) AS CantidadComentariosMenores
                FROM Post p
                INNER JOIN Comment c ON p.Id = c.PostId
                INNER JOIN [User] u ON c.UserId = u.Id
                WHERE DATEDIFF(YEAR, u.BirthDate, GETDATE()) < 18
                GROUP BY p.Id, p.Description;
                ";

        // Densidad de comentarios por día de la semana
        public static string DensidadComentariosPorDia = @"
                SELECT DATENAME(WEEKDAY, c.CommentDate) AS DiaSemana,
                       COUNT(c.Id) AS TotalComentarios,
                       COUNT(DISTINCT c.UserId) AS UsuariosUnicos
                FROM Comment c
                GROUP BY DATENAME(WEEKDAY, c.CommentDate);
                ";

        // Crecimiento mensual de comentarios
        public static string CrecimientoMensualComentarios = @"
                WITH ComentariosMensuales AS (
                    SELECT YEAR(c.CommentDate) AS Año,
                           MONTH(c.CommentDate) AS Mes,
                           COUNT(c.Id) AS TotalComentarios
                    FROM Comment c
                    GROUP BY YEAR(c.CommentDate), MONTH(c.CommentDate)
                )
                SELECT Año, Mes, TotalComentarios,
                       LAG(TotalComentarios, 1) OVER (ORDER BY Año, Mes) AS MesAnterior,
                       CASE 
                           WHEN LAG(TotalComentarios, 1) OVER (ORDER BY Año, Mes) = 0 THEN NULL
                           ELSE ((TotalComentarios - LAG(TotalComentarios, 1) OVER (ORDER BY Año, Mes)) * 100.0 /
                                 LAG(TotalComentarios, 1) OVER (ORDER BY Año, Mes))
                       END AS CrecimientoPorcentual
                FROM ComentariosMensuales;
                ";
    }
}
