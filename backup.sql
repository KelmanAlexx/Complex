--
-- PostgreSQL database dump
--

\restrict eLRW6M2rjgr4nTEbBHDRAAfS5xdcFJvrungbcbA7AFSz55IUYkGaeDqU2yhkie2

-- Dumped from database version 18.3
-- Dumped by pg_dump version 18.0

-- Started on 2026-12-25 10:20:28

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 219 (class 1259 OID 27329)
-- Name: order_included; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.order_included (
    id integer NOT NULL,
    fk_order integer NOT NULL,
    fk_product character varying(16) NOT NULL,
    units integer NOT NULL
);


ALTER TABLE public.order_included OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 27336)
-- Name: order_included_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.order_included_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.order_included_id_seq OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 27337)
-- Name: order_status; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.order_status (
    id integer NOT NULL,
    type character varying(32) NOT NULL
);


ALTER TABLE public.order_status OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 27342)
-- Name: order_status_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.order_status_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.order_status_id_seq OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 27343)
-- Name: orders; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.orders (
    id integer NOT NULL,
    order_date date NOT NULL,
    delivery_date date NOT NULL,
    fk_point integer NOT NULL,
    fk_user integer NOT NULL,
    code integer NOT NULL,
    fk_status integer NOT NULL
);


ALTER TABLE public.orders OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 27353)
-- Name: orders_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.orders_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.orders_id_seq OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 27354)
-- Name: pickup_points; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.pickup_points (
    id integer NOT NULL,
    adress character varying(256) NOT NULL
);


ALTER TABLE public.pickup_points OWNER TO postgres;

--
-- TOC entry 226 (class 1259 OID 27359)
-- Name: pickup_points_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.pickup_points_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.pickup_points_id_seq OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 27360)
-- Name: product_categories; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.product_categories (
    id integer NOT NULL,
    type character varying NOT NULL
);


ALTER TABLE public.product_categories OWNER TO postgres;

--
-- TOC entry 228 (class 1259 OID 27367)
-- Name: product_categories_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.product_categories_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.product_categories_id_seq OWNER TO postgres;

--
-- TOC entry 229 (class 1259 OID 27368)
-- Name: product_manufacturers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.product_manufacturers (
    id integer NOT NULL,
    type character varying NOT NULL
);


ALTER TABLE public.product_manufacturers OWNER TO postgres;

--
-- TOC entry 230 (class 1259 OID 27375)
-- Name: product_manufacturers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.product_manufacturers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.product_manufacturers_id_seq OWNER TO postgres;

--
-- TOC entry 231 (class 1259 OID 27376)
-- Name: product_supplyers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.product_supplyers (
    id integer NOT NULL,
    type character varying NOT NULL
);


ALTER TABLE public.product_supplyers OWNER TO postgres;

--
-- TOC entry 232 (class 1259 OID 27383)
-- Name: product_supplyers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.product_supplyers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.product_supplyers_id_seq OWNER TO postgres;

--
-- TOC entry 233 (class 1259 OID 27384)
-- Name: product_unit_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.product_unit_types (
    id integer NOT NULL,
    type character varying(16) NOT NULL
);


ALTER TABLE public.product_unit_types OWNER TO postgres;

--
-- TOC entry 234 (class 1259 OID 27389)
-- Name: product_unit_types_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.product_unit_types_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.product_unit_types_id_seq OWNER TO postgres;

--
-- TOC entry 235 (class 1259 OID 27390)
-- Name: products; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.products (
    articule character varying(16) NOT NULL,
    name character varying(256) NOT NULL,
    fk_unit_type integer NOT NULL,
    price integer NOT NULL,
    fk_supplyer integer NOT NULL,
    fk_manufacturer integer NOT NULL,
    fk_category integer NOT NULL,
    discount integer NOT NULL,
    units integer NOT NULL,
    description character varying(512) NOT NULL,
    photo character varying(512)
);


ALTER TABLE public.products OWNER TO postgres;

--
-- TOC entry 236 (class 1259 OID 27405)
-- Name: user_roles; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.user_roles (
    id integer NOT NULL,
    type character varying(64) NOT NULL
);


ALTER TABLE public.user_roles OWNER TO postgres;

--
-- TOC entry 237 (class 1259 OID 27410)
-- Name: user_roles_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.user_roles_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.user_roles_id_seq OWNER TO postgres;

--
-- TOC entry 238 (class 1259 OID 27411)
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    id integer NOT NULL,
    fk_role integer NOT NULL,
    full_name character varying(256) NOT NULL,
    login character varying(256) NOT NULL,
    password character varying(256) NOT NULL
);


ALTER TABLE public.users OWNER TO postgres;

--
-- TOC entry 239 (class 1259 OID 27421)
-- Name: users_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.users_id_seq OWNER TO postgres;

--
-- TOC entry 4983 (class 0 OID 27329)
-- Dependencies: 219
-- Data for Name: order_included; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (1, 1, 'А112Т4', 2);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (2, 2, 'H782T5', 1);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (3, 3, 'J384T6', 10);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (4, 4, 'F572H7', 5);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (5, 5, 'А112Т4', 2);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (6, 6, 'H782T5', 1);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (7, 7, 'J384T6', 10);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (8, 8, 'F572H7', 5);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (9, 9, 'B320R5', 5);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (10, 10, 'S213E3', 5);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (11, 1, 'F635R4', 2);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (12, 2, 'G783F5', 1);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (13, 3, 'D572U8', 10);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (14, 4, 'D329H3', 4);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (15, 5, 'F635R4', 2);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (16, 6, 'G783F5', 1);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (17, 7, 'D572U8', 10);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (18, 8, 'D329H3', 4);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (19, 9, 'G432E4', 1);
INSERT INTO public.order_included (id, fk_order, fk_product, units) VALUES (20, 10, 'E482R4', 5);


--
-- TOC entry 4985 (class 0 OID 27337)
-- Dependencies: 221
-- Data for Name: order_status; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.order_status (id, type) VALUES (1, 'Новый ');
INSERT INTO public.order_status (id, type) VALUES (2, 'Завершен');


--
-- TOC entry 4987 (class 0 OID 27343)
-- Dependencies: 223
-- Data for Name: orders; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (1, '2025-02-27', '2025-04-20', 1, 4, 901, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (2, '2025-03-28', '2025-04-21', 11, 1, 902, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (3, '2025-03-21', '2025-04-22', 2, 2, 903, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (4, '2025-02-20', '2025-04-23', 11, 3, 904, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (5, '2025-03-17', '2025-04-24', 2, 4, 905, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (6, '2025-03-01', '2025-04-25', 15, 1, 906, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (7, '2025-02-28', '2025-04-26', 3, 2, 907, 2);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (8, '2025-03-31', '2025-04-27', 19, 3, 908, 1);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (9, '2025-04-02', '2025-04-28', 5, 4, 909, 1);
INSERT INTO public.orders (id, order_date, delivery_date, fk_point, fk_user, code, fk_status) VALUES (10, '2025-04-03', '2025-04-29', 19, 4, 910, 1);


--
-- TOC entry 4989 (class 0 OID 27354)
-- Dependencies: 225
-- Data for Name: pickup_points; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.pickup_points (id, adress) VALUES (1, '420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO public.pickup_points (id, adress) VALUES (2, '125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO public.pickup_points (id, adress) VALUES (3, '630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO public.pickup_points (id, adress) VALUES (4, '400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO public.pickup_points (id, adress) VALUES (5, '614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO public.pickup_points (id, adress) VALUES (6, '410542, г. Лесной, ул. Светлая, 46');
INSERT INTO public.pickup_points (id, adress) VALUES (7, '620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO public.pickup_points (id, adress) VALUES (8, '443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO public.pickup_points (id, adress) VALUES (9, '603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO public.pickup_points (id, adress) VALUES (10, '603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO public.pickup_points (id, adress) VALUES (11, '410172, г. Лесной, ул. Северная, 13');
INSERT INTO public.pickup_points (id, adress) VALUES (12, '614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO public.pickup_points (id, adress) VALUES (13, '454311, г. Лесной, ул. Новая, 19');
INSERT INTO public.pickup_points (id, adress) VALUES (14, '660007, г. Лесной, ул. Октябрьская, 19');
INSERT INTO public.pickup_points (id, adress) VALUES (15, '603036, г. Лесной, ул. Садовая, 4');
INSERT INTO public.pickup_points (id, adress) VALUES (16, '394060, г. Лесной, ул. Фрунзе, 43');
INSERT INTO public.pickup_points (id, adress) VALUES (17, '410661, г. Лесной, ул. Школьная, 50');
INSERT INTO public.pickup_points (id, adress) VALUES (18, '625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO public.pickup_points (id, adress) VALUES (19, '625683, г. Лесной, ул. Марта, 8');
INSERT INTO public.pickup_points (id, adress) VALUES (20, '450983, г. Лесной, ул. Комсомольская, 26');
INSERT INTO public.pickup_points (id, adress) VALUES (21, '394782, г. Лесной, ул. Чехова, 3');
INSERT INTO public.pickup_points (id, adress) VALUES (22, '603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO public.pickup_points (id, adress) VALUES (23, '450558, г. Лесной, ул. Набережная, 30');
INSERT INTO public.pickup_points (id, adress) VALUES (24, '344288, г. Лесной, ул. Чехова, 1');
INSERT INTO public.pickup_points (id, adress) VALUES (25, '614164, г. Лесной, ул. Степная, 30');
INSERT INTO public.pickup_points (id, adress) VALUES (26, '394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO public.pickup_points (id, adress) VALUES (27, '660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO public.pickup_points (id, adress) VALUES (28, '125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO public.pickup_points (id, adress) VALUES (29, '125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO public.pickup_points (id, adress) VALUES (30, '625283, г. Лесной, ул. Победы, 46');
INSERT INTO public.pickup_points (id, adress) VALUES (31, '614753, г. Лесной, ул. Полевая, 35');
INSERT INTO public.pickup_points (id, adress) VALUES (32, '426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO public.pickup_points (id, adress) VALUES (33, '450375, г. Лесной, ул. Клубная, 44');
INSERT INTO public.pickup_points (id, adress) VALUES (34, '625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO public.pickup_points (id, adress) VALUES (35, '630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO public.pickup_points (id, adress) VALUES (36, '190949, г. Лесной, ул. Мичурина, 26');


--
-- TOC entry 4991 (class 0 OID 27360)
-- Dependencies: 227
-- Data for Name: product_categories; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.product_categories (id, type) VALUES (1, 'Масла и жидкости');
INSERT INTO public.product_categories (id, type) VALUES (2, 'Аксессуары');
INSERT INTO public.product_categories (id, type) VALUES (3, 'Автоэлектроника');
INSERT INTO public.product_categories (id, type) VALUES (4, 'Инструменты');
INSERT INTO public.product_categories (id, type) VALUES (5, 'Тормозная система');
INSERT INTO public.product_categories (id, type) VALUES (6, 'Система зажигания');
INSERT INTO public.product_categories (id, type) VALUES (7, 'Автокосметика');
INSERT INTO public.product_categories (id, type) VALUES (8, 'Автохимия');
INSERT INTO public.product_categories (id, type) VALUES (9, 'Фильтры');
INSERT INTO public.product_categories (id, type) VALUES (10, 'Электрооборудование');
INSERT INTO public.product_categories (id, type) VALUES (11, 'Освещение');


--
-- TOC entry 4993 (class 0 OID 27368)
-- Dependencies: 229
-- Data for Name: product_manufacturers; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.product_manufacturers (id, type) VALUES (1, 'Mobil 1');
INSERT INTO public.product_manufacturers (id, type) VALUES (2, 'Bosch');
INSERT INTO public.product_manufacturers (id, type) VALUES (3, '70mai');
INSERT INTO public.product_manufacturers (id, type) VALUES (4, 'Jonnesway');
INSERT INTO public.product_manufacturers (id, type) VALUES (5, 'Brembo');
INSERT INTO public.product_manufacturers (id, type) VALUES (6, 'NGK');
INSERT INTO public.product_manufacturers (id, type) VALUES (7, 'Grass');
INSERT INTO public.product_manufacturers (id, type) VALUES (8, 'Liqui Moly');
INSERT INTO public.product_manufacturers (id, type) VALUES (9, 'Mann-Filter');
INSERT INTO public.product_manufacturers (id, type) VALUES (10, 'Агрессор');
INSERT INTO public.product_manufacturers (id, type) VALUES (11, 'Castrol');
INSERT INTO public.product_manufacturers (id, type) VALUES (12, 'Varta');
INSERT INTO public.product_manufacturers (id, type) VALUES (13, 'Felix');
INSERT INTO public.product_manufacturers (id, type) VALUES (14, 'Baseus');
INSERT INTO public.product_manufacturers (id, type) VALUES (15, 'Depo');
INSERT INTO public.product_manufacturers (id, type) VALUES (16, 'Eikosha');
INSERT INTO public.product_manufacturers (id, type) VALUES (17, 'Goodyear');
INSERT INTO public.product_manufacturers (id, type) VALUES (18, 'Tplus');
INSERT INTO public.product_manufacturers (id, type) VALUES (19, 'Matrix');
INSERT INTO public.product_manufacturers (id, type) VALUES (20, 'Heyner');
INSERT INTO public.product_manufacturers (id, type) VALUES (21, 'Airline');
INSERT INTO public.product_manufacturers (id, type) VALUES (22, 'Launch');
INSERT INTO public.product_manufacturers (id, type) VALUES (23, 'Автопилот');
INSERT INTO public.product_manufacturers (id, type) VALUES (24, 'Top Gear');
INSERT INTO public.product_manufacturers (id, type) VALUES (25, 'Neoline');
INSERT INTO public.product_manufacturers (id, type) VALUES (26, 'WD-40');
INSERT INTO public.product_manufacturers (id, type) VALUES (27, 'Runway');
INSERT INTO public.product_manufacturers (id, type) VALUES (28, 'Turtle Wax');


--
-- TOC entry 4995 (class 0 OID 27376)
-- Dependencies: 231
-- Data for Name: product_supplyers; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.product_supplyers (id, type) VALUES (1, 'Авто-Евро');
INSERT INTO public.product_supplyers (id, type) VALUES (2, 'Запчасти-РФ');


--
-- TOC entry 4997 (class 0 OID 27384)
-- Dependencies: 233
-- Data for Name: product_unit_types; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.product_unit_types (id, type) VALUES (1, 'шт.');


--
-- TOC entry 4999 (class 0 OID 27390)
-- Dependencies: 235
-- Data for Name: products; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('А112Т4', 'Моторное масло', 1, 4990, 1, 1, 1, 3, 6, 'Моторное масло Mobil 1 ESP 5W-30 синтетическое, 4 л', '1.jpg');
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('F635R4', 'Щетки стеклооч.', 1, 3244, 2, 2, 2, 2, 13, 'Комплект бескаркасных щеток стеклоочистителя Bosch Aerotwin AM462S', '2.jpg');
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('H782T5', 'Видеорегистратор', 1, 4499, 1, 3, 3, 4, 5, 'Видеорегистратор 70mai Dash Cam M300, цвет: черный', '3.jpg');
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('G783F5', 'Набор инструментов', 1, 5900, 1, 4, 4, 2, 8, 'Набор универсальный Jonnesway (82 предмета), хром-ванадий', '4.jpg');
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('J384T6', 'Тормозные колодки', 1, 3800, 2, 5, 5, 2, 16, 'Колодки тормозные дисковые передние Brembo P 85 020', '5.jpg');
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('D572U8', 'Свечи зажигания', 1, 4100, 2, 6, 6, 3, 6, 'Комплект иридиевых свечей зажигания NGK Laser Iridium (4 шт.)', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('F572H7', 'Автошампунь', 1, 2700, 1, 7, 7, 2, 14, 'Концентрированный автошампунь для бесконтактной мойки Grass Active Foam, 5 л', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('D329H3', 'Очиститель кондиц.', 1, 1890, 2, 8, 8, 4, 4, 'Очиститель кондиционера Liqui Moly Klima-Anlagen-Reiniger, 250 мл', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('B320R5', 'Фильтр воздушный', 1, 4300, 1, 9, 9, 2, 6, 'Фильтр воздушный двигателя Mann-Filter C 30 005', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('G432E4', 'Компрессор', 1, 2800, 1, 10, 2, 3, 15, 'Автомобильный компрессор Агрессор AGR-50, производительность 50 л/мин', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('S213E3', 'Фильтр масляный', 1, 2156, 2, 9, 9, 3, 6, 'Фильтр масляный Mann-Filter W 712/94', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('E482R4', 'Тормозная жидкость', 1, 1800, 1, 11, 1, 2, 14, 'Тормозная жидкость Castrol DOT4 Brake Fluid, 1 л', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('S634B5', 'Автомобильный АКБ', 1, 5500, 2, 12, 10, 3, 0, 'Аккумулятор автомобильный Varta Blue Dynamic D59 60Ah', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('K345R4', 'Антифриз', 1, 2100, 2, 13, 1, 2, 3, 'Антифриз Felix Carbox G12+ красный готовый, 5 кг', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('O754F4', 'Пусковое устр.', 1, 5400, 2, 14, 3, 4, 18, 'Пусковое зарядное устройство (джамп-стартер) Baseus Super Energy Air', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('G531F4', 'Фара противотум.', 1, 6600, 1, 15, 11, 12, 9, 'Противотуманная фара Depo левая/правая, цоколь H11', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('J542F5', 'Ароматизатор', 1, 500, 1, 16, 2, 13, 0, 'Меловой ароматизатор Eikosha Air Spencer, аромат Squash', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('B431R5', 'Щетка от снега', 1, 2700, 2, 17, 2, 2, 5, 'Щетка-скребок Goodyear со съемной телескопической ручкой', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('P764G4', 'Трос буксировочный', 1, 6800, 1, 18, 2, 15, 15, 'Трос буксировочный динамический Tplus, нагрузка до 9 тонн', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('C436G5', 'Домкрат', 1, 10200, 1, 19, 4, 15, 9, 'Домкрат подкатной гидравлический Matrix, грузоподъемность 3 тонны', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('F427R5', 'Насос ножной', 1, 11800, 2, 20, 4, 15, 11, 'Насос ножной двухпоршневой Heyner PedalPower PRO с манометром', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('N457T5', 'Знак авар. остановки', 1, 4600, 1, 21, 2, 3, 13, 'Знак аварийной остановки Airline нового образца в пластиковом боксе', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('D364R4', 'Автосканер OBD2', 1, 12400, 1, 22, 3, 16, 5, 'Мультимарочный автосканер Launch Creader CR3001 OBD2', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('S326R5', 'Накидка на сиденье', 1, 9900, 2, 23, 2, 17, 15, 'Меховая накидка на сиденье из натуральной овчины, цвет серый', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('L754R4', 'Влажные салфетки', 1, 1700, 1, 24, 7, 2, 7, 'Очищающие салфетки для кожаного салона Top Gear, 30 шт.', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('M542T5', 'Радар-детектор', 1, 2800, 2, 25, 3, 18, 3, 'Радар-детектор Neoline X-COP 4200 с GPS-базой', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('D268G5', 'Стеклоомыватель', 1, 4399, 2, 8, 8, 3, 12, 'Зимняя жидкость стеклоомывателя Liqui Moly Antifrost -25C, 4 л', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('T324F5', 'Смазка силиконовая', 1, 4699, 1, 26, 8, 2, 5, 'Силиконовая смазка-спрей WD-40 Specialist водостойкая', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('K358H6', 'Размораживатель', 1, 599, 1, 27, 8, 20, 2, 'Размораживатель стекол и замков Runway аэрозоль, 500 мл', NULL);
INSERT INTO public.products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES ('H535R5', 'Полироль пластика', 1, 2300, 2, 28, 7, 2, 7, 'Полироль для матового пластика Turtle Wax Fresh Shine', NULL);


--
-- TOC entry 5000 (class 0 OID 27405)
-- Dependencies: 236
-- Data for Name: user_roles; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.user_roles (id, type) VALUES (1, 'Администратор');
INSERT INTO public.user_roles (id, type) VALUES (2, 'Менеджер');
INSERT INTO public.user_roles (id, type) VALUES (3, 'Авторизированный клиент');


--
-- TOC entry 5002 (class 0 OID 27411)
-- Dependencies: 238
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (1, 1, 'Никифорова Весения Николаевна', '94d5ous@gmail.com', 'uzWC67');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (2, 1, 'Сазонов Руслан Германович', 'uth4iz@mail.com', '2L6KZG');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (3, 1, 'Одинцов Серафим Артёмович', 'yzls62@outlook.com', 'JlFRCZ');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (4, 2, 'Степанов Михаил Артёмович', '1diph5e@tutanota.com', '8ntwUp');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (5, 2, 'Ворсин Петр Евгеньевич', 'tjde7c@yahoo.com', 'YOyhfR');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (6, 2, 'Старикова Елена Павловна', 'wpmrc3do@tutanota.com', 'RSbvHv');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (7, 3, 'Михайлюк Анна Вячеславовна', '5d4zbu@tutanota.com', 'rwVDh9');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (8, 3, 'Ситдикова Елена Анатольевна', 'ptec8ym@yahoo.com', 'LdNyos');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (9, 3, 'Никитин Александр Иванович', '1qz4kw@mail.com', 'gynQMT');
INSERT INTO public.users (id, fk_role, full_name, login, password) VALUES (10, 3, 'Петрова Анастасия Валерьевна', '4np6se@mail.com', 'AtnDjr');


--
-- TOC entry 5009 (class 0 OID 0)
-- Dependencies: 220
-- Name: order_included_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.order_included_id_seq', 1, false);


--
-- TOC entry 5010 (class 0 OID 0)
-- Dependencies: 222
-- Name: order_status_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.order_status_id_seq', 1, false);


--
-- TOC entry 5011 (class 0 OID 0)
-- Dependencies: 224
-- Name: orders_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.orders_id_seq', 1, false);


--
-- TOC entry 5012 (class 0 OID 0)
-- Dependencies: 226
-- Name: pickup_points_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.pickup_points_id_seq', 1, false);


--
-- TOC entry 5013 (class 0 OID 0)
-- Dependencies: 228
-- Name: product_categories_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_categories_id_seq', 1, false);


--
-- TOC entry 5014 (class 0 OID 0)
-- Dependencies: 230
-- Name: product_manufacturers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_manufacturers_id_seq', 1, false);


--
-- TOC entry 5015 (class 0 OID 0)
-- Dependencies: 232
-- Name: product_supplyers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_supplyers_id_seq', 1, false);


--
-- TOC entry 5016 (class 0 OID 0)
-- Dependencies: 234
-- Name: product_unit_types_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.product_unit_types_id_seq', 1, false);


--
-- TOC entry 5017 (class 0 OID 0)
-- Dependencies: 237
-- Name: user_roles_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.user_roles_id_seq', 1, false);


--
-- TOC entry 5018 (class 0 OID 0)
-- Dependencies: 239
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.users_id_seq', 1, false);


--
-- TOC entry 4805 (class 2606 OID 27423)
-- Name: order_included order_included_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.order_included
    ADD CONSTRAINT order_included_pkey PRIMARY KEY (id);


--
-- TOC entry 4807 (class 2606 OID 27425)
-- Name: order_status order_status_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.order_status
    ADD CONSTRAINT order_status_pkey PRIMARY KEY (id);


--
-- TOC entry 4809 (class 2606 OID 27427)
-- Name: orders orders_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orders
    ADD CONSTRAINT orders_pkey PRIMARY KEY (id);


--
-- TOC entry 4811 (class 2606 OID 27429)
-- Name: pickup_points pickup_points_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pickup_points
    ADD CONSTRAINT pickup_points_pkey PRIMARY KEY (id);


--
-- TOC entry 4813 (class 2606 OID 27431)
-- Name: product_categories product_categories_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product_categories
    ADD CONSTRAINT product_categories_pkey PRIMARY KEY (id);


--
-- TOC entry 4815 (class 2606 OID 27433)
-- Name: product_manufacturers product_manufacturers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product_manufacturers
    ADD CONSTRAINT product_manufacturers_pkey PRIMARY KEY (id);


--
-- TOC entry 4817 (class 2606 OID 27435)
-- Name: product_supplyers product_supplyers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product_supplyers
    ADD CONSTRAINT product_supplyers_pkey PRIMARY KEY (id);


--
-- TOC entry 4819 (class 2606 OID 27437)
-- Name: product_unit_types product_unit_types_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product_unit_types
    ADD CONSTRAINT product_unit_types_pkey PRIMARY KEY (id);


--
-- TOC entry 4821 (class 2606 OID 27439)
-- Name: products products_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_pkey PRIMARY KEY (articule);


--
-- TOC entry 4823 (class 2606 OID 27441)
-- Name: user_roles user_roles_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.user_roles
    ADD CONSTRAINT user_roles_pkey PRIMARY KEY (id);


--
-- TOC entry 4825 (class 2606 OID 27443)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- TOC entry 4826 (class 2606 OID 27444)
-- Name: order_included order_included_fk_order_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.order_included
    ADD CONSTRAINT order_included_fk_order_fkey FOREIGN KEY (fk_order) REFERENCES public.orders(id);


--
-- TOC entry 4827 (class 2606 OID 27449)
-- Name: order_included order_included_fk_product_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.order_included
    ADD CONSTRAINT order_included_fk_product_fkey FOREIGN KEY (fk_product) REFERENCES public.products(articule);


--
-- TOC entry 4828 (class 2606 OID 27454)
-- Name: orders orders_fk_point_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orders
    ADD CONSTRAINT orders_fk_point_fkey FOREIGN KEY (fk_point) REFERENCES public.pickup_points(id);


--
-- TOC entry 4829 (class 2606 OID 27459)
-- Name: orders orders_fk_status_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orders
    ADD CONSTRAINT orders_fk_status_fkey FOREIGN KEY (fk_status) REFERENCES public.order_status(id);


--
-- TOC entry 4830 (class 2606 OID 27464)
-- Name: orders orders_fk_user_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.orders
    ADD CONSTRAINT orders_fk_user_fkey FOREIGN KEY (fk_user) REFERENCES public.users(id);


--
-- TOC entry 4831 (class 2606 OID 27469)
-- Name: products products_fk_category_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_fk_category_fkey FOREIGN KEY (fk_category) REFERENCES public.product_categories(id);


--
-- TOC entry 4832 (class 2606 OID 27474)
-- Name: products products_fk_manufacturer_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_fk_manufacturer_fkey FOREIGN KEY (fk_manufacturer) REFERENCES public.product_manufacturers(id);


--
-- TOC entry 4833 (class 2606 OID 27479)
-- Name: products products_fk_supplyer_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_fk_supplyer_fkey FOREIGN KEY (fk_supplyer) REFERENCES public.product_supplyers(id);


--
-- TOC entry 4834 (class 2606 OID 27484)
-- Name: products products_fk_unit_type_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_fk_unit_type_fkey FOREIGN KEY (fk_unit_type) REFERENCES public.product_unit_types(id);


--
-- TOC entry 4835 (class 2606 OID 27489)
-- Name: users users_fk_role_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_fk_role_fkey FOREIGN KEY (fk_role) REFERENCES public.user_roles(id);


-- Completed on 2026-12-25 10:20:28

--
-- PostgreSQL database dump complete
--

\unrestrict eLRW6M2rjgr4nTEbBHDRAAfS5xdcFJvrungbcbA7AFSz55IUYkGaeDqU2yhkie2

