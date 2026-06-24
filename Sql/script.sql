DROP TABLE IF EXISTS tb_det_log;
DROP TABLE IF EXISTS tb_master_control;

CREATE TABLE tb_master_control
(
    id SERIAL PRIMARY KEY,
    fecha_ejecucion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    n INTEGER NOT NULL,
    coord_x INTEGER NOT NULL,
    coord_y INTEGER NOT NULL
);

CREATE TABLE tb_det_log
(
    id SERIAL PRIMARY KEY,
    master_id INTEGER NOT NULL,
    paso INTEGER NOT NULL,
    coord_x INTEGER NOT NULL,
    coord_y INTEGER NOT NULL,

    CONSTRAINT fk_det_master
        FOREIGN KEY(master_id)
        REFERENCES tb_master_control(id)
        ON DELETE CASCADE
);