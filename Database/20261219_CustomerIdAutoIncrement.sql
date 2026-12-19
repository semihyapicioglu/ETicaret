ALTER TABLE `Address` DROP FOREIGN KEY `FK_Address_Customer`;
ALTER TABLE `Like` DROP FOREIGN KEY `FK_Like_Customer`;
ALTER TABLE `Order` DROP FOREIGN KEY `FK_Order_Customer`;

ALTER TABLE `Customer`
    MODIFY COLUMN `ID` INT NOT NULL AUTO_INCREMENT;

ALTER TABLE `Address`
    ADD CONSTRAINT `FK_Address_Customer`
    FOREIGN KEY (`CustomerID`) REFERENCES `Customer` (`ID`);

ALTER TABLE `Like`
    ADD CONSTRAINT `FK_Like_Customer`
    FOREIGN KEY (`CustomerID`) REFERENCES `Customer` (`ID`);

ALTER TABLE `Order`
    ADD CONSTRAINT `FK_Order_Customer`
    FOREIGN KEY (`CustomerID`) REFERENCES `Customer` (`ID`);
