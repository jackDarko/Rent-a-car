--
-- PostgreSQL database dump
--

\restrict 8FU5VOV6yPLrsPYOMvVhfnOt6Ak2cw1elujwnXrkLLBgMRwkAOU7ORsbZvdLK0d

-- Dumped from database version 18.2
-- Dumped by pg_dump version 18.2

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
-- Name: Cars; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Cars" (
    id integer NOT NULL,
    brand text,
    color text,
    year integer,
    model text,
    transmission text,
    passengers integer,
    image_url text,
    price_per_day integer
);


ALTER TABLE public."Cars" OWNER TO postgres;

--
-- Name: Cars_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Cars" ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Cars_id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    MAXVALUE 999999
    CACHE 1
);


--
-- Name: cars2; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cars2 (
    namecars text
);


ALTER TABLE public.cars2 OWNER TO postgres;

--
-- Name: cars3; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.cars3 (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    brand character varying(100) NOT NULL,
    model character varying(100) NOT NULL,
    year integer NOT NULL,
    price_per_day numeric(10,2) NOT NULL,
    color character varying(50),
    transmission character varying(20) NOT NULL,
    fuel_type character varying(20) NOT NULL,
    passengers integer NOT NULL,
    image_url text,
    is_active boolean DEFAULT true NOT NULL,
    created_at timestamp without time zone DEFAULT now() NOT NULL,
    updated_at timestamp without time zone DEFAULT now() NOT NULL
);


ALTER TABLE public.cars3 OWNER TO postgres;

--
-- Name: Cars Cars_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Cars"
    ADD CONSTRAINT "Cars_pkey" PRIMARY KEY (id);


--
-- Name: cars3 cars3_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.cars3
    ADD CONSTRAINT cars3_pkey PRIMARY KEY (id);


--
-- PostgreSQL database dump complete
--

\unrestrict 8FU5VOV6yPLrsPYOMvVhfnOt6Ak2cw1elujwnXrkLLBgMRwkAOU7ORsbZvdLK0d

