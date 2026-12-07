USE databaseRiscoERabisco;

-- ============================================================================
-- SCRIPT DML / SEED — RISCO & RABISCO
-- Dados fictícios (2 registros por tabela) para testes da aplicação
-- ============================================================================

-- 1. Tabela Usuario (Id_Usuario = 1 reservado para o Administrador e Senha="Adm12345")
INSERT INTO Usuario (Nome, Email, Senha) VALUES
('Adm', 'Adm123@gmail.com', 'AQAAAAIAAYagAAAAEKjHDV5B9R1Wv4ZjDL1JrsNGtfk9vEB0EYzAd0ezbovsvd195QdLhr1qOLanblbHQA=='),
('Ana Beatriz Silva', 'ana.silva@email.com', 'AQAAAAIAAYagAAAAEKjHDV5B9R1Wv4ZjDL1JrsNGtfk9vEB0EYzAd0ezbovsvd195QdLhr1qOLanblbHQA==');

-- 2. Tabela Tarefa (Categorias normalizadas em minúsculas, conforme RN03)
INSERT INTO Tarefa (Id_Usuario, TextoTarefa, Categoria, StatusConclusao) VALUES
(1, 'Revisar logs de acesso e monitoramento da API no Render', 'sistema', FALSE),
(2, 'Finalizar slides do Pitch Técnico para apresentação do SENAI', 'estudos', FALSE);

-- 3. Tabela ResetSenhaToken (1 ativo e 1 já utilizado)
INSERT INTO ResetSenhaToken (Email, Token, DataExpiracao, Usado) VALUES
('ana.silva@email.com', 'rst_tok_98a7b6c5d4e3f2a1001', DATE_ADD(NOW(), INTERVAL 15 MINUTE), FALSE),
('ana.silva@email.com', 'rst_tok_554433221100ffeedd005', DATE_SUB(NOW(), INTERVAL 1 DAY), TRUE);

-- 4. Tabela usuario_pendente (1 válido e 1 expirado)
INSERT INTO usuario_pendente (Nome, Email, SenhaHash, Token, DataExpiracao) VALUES
('Fernanda Almeida', 'fernanda.almeida@email.com', 'AQAAAAIAAYagAAAAEKjHDV5B9R1Wv4ZjDL1JrsNGtfk9vEB0EYzAd0ezbovsvd195QdLhr1qOLanblbHQA==', 'cad_tok_01a2b3c4d5e6f701', DATE_ADD(NOW(), INTERVAL 15 MINUTE)),
('Juliana Rocha', 'juliana.rocha@email.com', 'AQAAAAIAAYagAAAAEKjHDV5B9R1Wv4ZjDL1JrsNGtfk9vEB0EYzAd0ezbovsvd195QdLhr1qOLanblbHQA==', 'cad_tok_03c4d5e6f7a8b903', DATE_SUB(NOW(), INTERVAL 30 MINUTE));