using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RiscoERabisco.Models;

public partial class DatabaseRiscoErabiscoContext : DbContext
{
    public DatabaseRiscoErabiscoContext()
    {
    }

    public DatabaseRiscoErabiscoContext(DbContextOptions<DatabaseRiscoErabiscoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tarefa> Tarefas { get; set; }

    public virtual DbSet<ResetSenhaToken> ResetSenhaToken { get; set; }

    public virtual DbSet<UsuarioPendente> UsuarioPendente { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.HasKey(e => e.IdTarefa).HasName("PRIMARY");

            entity.ToTable("tarefa");

            entity.HasIndex(e => e.IdUsuario, "Id_Usuario");

            entity.Property(e => e.IdTarefa)
                .HasColumnType("int(11)")
                .HasColumnName("Id_Tarefa");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("Id_Usuario");
            entity.Property(e => e.TextoTarefa).HasMaxLength(1000);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Tarefas)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("tarefa_ibfk_1");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("Id_Usuario");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.Senha).HasMaxLength(255);
        });

        modelBuilder.Entity<ResetSenhaToken>(entity =>
        {
            entity.HasKey(e => e.IdTokenReset).HasName("PRIMARY");

            entity.ToTable("resetsenhatoken"); // Nome da tabela no MySQL

            entity.Property(e => e.IdTokenReset)
                .HasColumnType("int(11)")
                .HasColumnName("Id_TokenReset");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Token).HasMaxLength(255);
            entity.Property(e => e.DataExpiracao).HasColumnType("datetime");
            entity.Property(e => e.Usado).HasColumnType("tinyint(1)"); // Ou bool dependendo do mapeamento padrão
        });

        modelBuilder.Entity<UsuarioPendente>(entity =>
        {
            entity.HasKey(e => e.IdPendente).HasName("PRIMARY");
            entity.ToTable("usuario_pendente");
            entity.Property(e => e.IdPendente).HasColumnName("Id_Pendente");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.SenhaHash).HasMaxLength(255);
            entity.Property(e => e.Token).HasMaxLength(255);
            entity.Property(e => e.DataExpiracao).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
