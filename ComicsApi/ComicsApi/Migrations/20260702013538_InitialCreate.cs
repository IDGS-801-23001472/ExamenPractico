using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ComicsApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Productos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Marvel Comics" },
                    { 2, "DC Comics" },
                    { 3, "Image Comics" }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Imagen", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, 2, "Buddy Baker is looking to get back in the superhero game, maybe even join up with the Justice League International. But does Animal Man have what it takes? Grant Morrison, known for their critically acclaimed work in the British weekly 2000 A.D., makes their DC Comics debut with this reworking of a classic DC hero!", "https://s3.amazonaws.com/comicgeeks/comics/covers/large-2454952.jpg?1778535610", "Animal Man (1988)", 89m },
                    { 2, 1, "Horror has a name. You'd never notice the man. He doesn't like to be noticed. He's quiet. Calm. Never complains. If someone were to walk up and shoot him in the head... all he'd do is die. Until night falls. And someone else gets up again. The man's name is Banner. The horror is the Immortal Hulk.", "https://s3.amazonaws.com/comicgeeks/comics/covers/large-4507449.jpg?1782399910", "Immortal Hulk (2018)", 199m },
                    { 3, 3, "Theresa, the daughter of a small-town \"psychic\" fraud, returns home to care for her ailing mother, however begrudgingly. But when Theresa discovers that there may be more to the magic than she originally believed, she'll find herself caught up in a town that desperately needs her help...", "https://s3.amazonaws.com/comicgeeks/comics/covers/large-5231940.jpg?1757617693", "Minor Arcana (2024)", 199m },
                    { 4, 1, "Throughout the ages, the gods of the Marvel Universe have been vanishing, their mortal worshippers left in chaos. NOW! the Mighty Thor follows a trail of blood that threatens to consume his past, present and future selves. The only hope for these ravaged worlds lies with the God of Thunder unraveling the gruesome mystery of the God Butcher!", "https://s3.amazonaws.com/comicgeeks/comics/covers/large-6199962.jpg?1735546747", "Thor: God of Thunder (2012)", 139m },
                    { 5, 2, "Outside the town of Limbo, North Carolina Swamp Thing encounters a trio of hunters. They return to town and tell their story to the townspeople.  Also in town is Mr. Kay, who is searching for Swamp Thing.  Meanwhile, Swamp Thing has met a small girl. \r\n\r\nA criminal pastor has duped one of his followers into acting as a drug courier, thus enters the Phantom Stranger.", "https://s3.amazonaws.com/comicgeeks/comics/covers/large-5364647.jpg?1728600110", "The Saga of the Swamp Thing (1982)", 119m },
                    { 6, 3, "Chocolate, vanilla, existential horror, drug addiction, musical fantasy... there’s a flavor for everyone’s misery.\r\nICE CREAM MAN is a genre-defying comic book series featuring disparate “one-shot” tales of sorrow, wonder, and redemption. Each installment features its own cast of strange characters, dealing with their own special sundae of suffering. And on the periphery of all of them, like the twinkly music of his colorful truck, is the Ice Cream Man—a weaver of stories, a purveyor of sweet treats. Friend. Foe. God. Demon. The man who, with a snap of his fingers—lickety split!—can change the course of your life forever.", "https://m.media-amazon.com/images/I/81TmHlRleJL._AC_UF1000,1000_QL80_.jpg", "Ice Cream Man (2018)", 89m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos",
                column: "CategoriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Categorias");
        }
    }
}
