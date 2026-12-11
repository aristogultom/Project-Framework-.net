-- Apply once to the existing warnet_management_db schema.
-- Backs up no data and does not delete existing rows; it changes FK delete rules.

ALTER TABLE rental_sessions
    DROP FOREIGN KEY fk_wm_rental_computer_del,
    DROP FOREIGN KEY fk_wm_rental_operator_del,
    DROP FOREIGN KEY fk_wm_rental_package_del,
    ADD CONSTRAINT fk_safe_rental_computer
        FOREIGN KEY (computer_id) REFERENCES computers (computer_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    ADD CONSTRAINT fk_safe_rental_operator
        FOREIGN KEY (operator_id) REFERENCES users (user_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    ADD CONSTRAINT fk_safe_rental_package
        FOREIGN KEY (package_id) REFERENCES packages (package_id)
        ON DELETE RESTRICT ON UPDATE CASCADE;

ALTER TABLE product_sales
    DROP FOREIGN KEY fk_wm_sale_operator_del,
    ADD CONSTRAINT fk_safe_sale_operator
        FOREIGN KEY (operator_id) REFERENCES users (user_id)
        ON DELETE RESTRICT ON UPDATE CASCADE;

ALTER TABLE income_records
    DROP FOREIGN KEY fk_wm_income_rental_del,
    DROP FOREIGN KEY fk_wm_income_sale_del,
    DROP FOREIGN KEY fk_wm_income_user_del,
    ADD CONSTRAINT fk_safe_income_rental
        FOREIGN KEY (rental_session_id) REFERENCES rental_sessions (rental_session_id)
        ON DELETE SET NULL ON UPDATE CASCADE,
    ADD CONSTRAINT fk_safe_income_sale
        FOREIGN KEY (product_sale_id) REFERENCES product_sales (product_sale_id)
        ON DELETE SET NULL ON UPDATE CASCADE,
    ADD CONSTRAINT fk_safe_income_user
        FOREIGN KEY (recorded_by) REFERENCES users (user_id)
        ON DELETE RESTRICT ON UPDATE CASCADE;

ALTER TABLE payments
    DROP FOREIGN KEY fk_payment_income,
    DROP FOREIGN KEY fk_wm_payment_user_del,
    ADD CONSTRAINT fk_safe_payment_income
        FOREIGN KEY (income_record_id) REFERENCES income_records (income_record_id)
        ON DELETE RESTRICT ON UPDATE RESTRICT,
    ADD CONSTRAINT fk_safe_payment_user
        FOREIGN KEY (received_by) REFERENCES users (user_id)
        ON DELETE RESTRICT ON UPDATE CASCADE;
