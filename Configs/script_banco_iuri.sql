CREATE DATABASE iuri;
USE iuri;

CREATE TABLE veiculo (
    ID INT NOT NULL AUTO_INCREMENT,
    Placa VARCHAR(10) NOT NULL,
    Marca VARCHAR(100) NOT NULL,
    Modelo VARCHAR(100) NOT NULL,
    Ano INT NOT NULL,
    Cor VARCHAR(50) NOT NULL,
    Combustivel VARCHAR(50) NOT NULL,
    Quilometragem INT NOT NULL,
    Valor DECIMAL(12,2) NOT NULL,
    PRIMARY KEY (ID)
);

INSERT INTO veiculo (Placa, Marca, Modelo, Ano, Cor, Combustivel, Quilometragem, Valor)
VALUES ('ABC1D23', 'Fiat', 'Uno', 2018, 'Prata', 'Flex', 54000, 28500.00);