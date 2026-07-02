using ComicsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComicsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Producto> Productos => Set<Producto>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Marvel Comics" },
                new Categoria { Id = 2, Nombre = "DC Comics" },
                new Categoria { Id = 3, Nombre = "Image Comics" }
            );

            modelBuilder.Entity<Producto>().HasData(
                new Producto
                {
                    Id = 1,
                    Nombre = "Animal Man (1988)",
                    Descripcion = "Buddy Baker is looking to get back in the superhero game, maybe even join up with the Justice League International. But does Animal Man have what it takes? Grant Morrison, known for their critically acclaimed work in the British weekly 2000 A.D., makes their DC Comics debut with this reworking of a classic DC hero!",
                    Precio = 89,
                    Imagen = "https://s3.amazonaws.com/comicgeeks/comics/covers/large-2454952.jpg?1778535610",
                    CategoriaId = 2
                },
                new Producto
                {
                    Id = 2,
                    Nombre = "Immortal Hulk (2018)",
                    Descripcion = "Horror has a name. You'd never notice the man. He doesn't like to be noticed. He's quiet. Calm. Never complains. If someone were to walk up and shoot him in the head... all he'd do is die. Until night falls. And someone else gets up again. The man's name is Banner. The horror is the Immortal Hulk.",
                    Precio = 199,
                    Imagen = "https://s3.amazonaws.com/comicgeeks/comics/covers/large-4507449.jpg?1782399910",
                    CategoriaId = 1
                },
                new Producto
                {
                    Id = 3,
                    Nombre = "Minor Arcana (2024)",
                    Descripcion = "Theresa, the daughter of a small-town \"psychic\" fraud, returns home to care for her ailing mother, however begrudgingly. But when Theresa discovers that there may be more to the magic than she originally believed, she'll find herself caught up in a town that desperately needs her help...",
                    Precio = 199,
                    Imagen = "https://s3.amazonaws.com/comicgeeks/comics/covers/large-5231940.jpg?1757617693",
                    CategoriaId = 3
                },
                new Producto
                {
                    Id = 4,
                    Nombre = "Thor: God of Thunder (2012)",
                    Descripcion = "Throughout the ages, the gods of the Marvel Universe have been vanishing, their mortal worshippers left in chaos. NOW! the Mighty Thor follows a trail of blood that threatens to consume his past, present and future selves. The only hope for these ravaged worlds lies with the God of Thunder unraveling the gruesome mystery of the God Butcher!",
                    Precio = 139,
                    Imagen = "https://s3.amazonaws.com/comicgeeks/comics/covers/large-6199962.jpg?1735546747",
                    CategoriaId = 1
                },
                new Producto
                {
                    Id = 5,
                    Nombre = "The Saga of the Swamp Thing (1982)",
                    Descripcion = "Outside the town of Limbo, North Carolina Swamp Thing encounters a trio of hunters. They return to town and tell their story to the townspeople.  Also in town is Mr. Kay, who is searching for Swamp Thing.  Meanwhile, Swamp Thing has met a small girl. \r\n\r\nA criminal pastor has duped one of his followers into acting as a drug courier, thus enters the Phantom Stranger.",
                    Precio = 119,
                    Imagen = "https://s3.amazonaws.com/comicgeeks/comics/covers/large-5364647.jpg?1728600110",
                    CategoriaId = 2
                },
                new Producto
                {
                    Id = 6,
                    Nombre = "Ice Cream Man (2018)",
                    Descripcion = "Chocolate, vanilla, existential horror, drug addiction, musical fantasy... there’s a flavor for everyone’s misery.\r\nICE CREAM MAN is a genre-defying comic book series featuring disparate “one-shot” tales of sorrow, wonder, and redemption. Each installment features its own cast of strange characters, dealing with their own special sundae of suffering. And on the periphery of all of them, like the twinkly music of his colorful truck, is the Ice Cream Man—a weaver of stories, a purveyor of sweet treats. Friend. Foe. God. Demon. The man who, with a snap of his fingers—lickety split!—can change the course of your life forever.",
                    Precio = 89,
                    Imagen = "https://s3.amazonaws.com/comicgeeks/comics/covers/large-4815071.jpg?1768216369",
                    CategoriaId = 3
                }
            );
        }
    }
}