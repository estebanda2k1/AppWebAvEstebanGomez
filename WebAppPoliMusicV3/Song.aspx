<%@ Page Title="Canciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .song-page { --song-bg: #0b0d13; --song-panel: #151923; --song-panel-light: #202636; --song-muted: #9da6ba; --song-text: #f7f8fb; --song-accent: #1ed760; background: radial-gradient(circle at 85% 0, #263d35 0, transparent 30rem), var(--song-bg); border-radius: 22px; color: var(--song-text); margin: -15px 0 0; min-height: 690px; overflow: hidden; padding: 38px clamp(22px, 5vw, 72px); }
        .song-page * { box-sizing: border-box; }
        .song-topbar { align-items: center; display: flex; justify-content: space-between; margin-bottom: 42px; }
        .song-welcome small { color: var(--song-muted); display: block; font-size: 13px; margin-bottom: 8px; }
        .song-welcome h1 { font-size: clamp(28px, 4vw, 46px); letter-spacing: -1.8px; margin: 0; }
        .song-count { color: var(--song-muted); font-size: 13px; }
        .song-hero { background: linear-gradient(120deg, #183d30, #1d2b2c 58%, #172027); border: 1px solid rgba(30,215,96,.2); border-radius: 22px; margin-bottom: 34px; overflow: hidden; padding: 28px 32px; position: relative; }
        .song-hero:after { border: 1px solid rgba(255,255,255,.1); border-radius: 50%; content: ""; height: 245px; position: absolute; right: 7%; top: -110px; width: 245px; }
        .song-hero strong { color: #b7f5c9; font-size: 11px; letter-spacing: 1.7px; text-transform: uppercase; }
        .song-hero h2 { font-size: clamp(23px, 3vw, 34px); letter-spacing: -1px; margin: 13px 0 8px; position: relative; z-index: 1; }
        .song-hero p { color: #c4d2cb; margin: 0; position: relative; z-index: 1; }
        .song-section-head { align-items: end; display: flex; justify-content: space-between; margin-bottom: 17px; }
        .song-section-head h2 { font-size: 21px; margin: 0; }
        .song-search { background: var(--song-panel); border: 1px solid rgba(255,255,255,.1); border-radius: 22px; color: var(--song-text); max-width: 240px; outline: 0; padding: 10px 15px; width: 40%; }
        .song-search:focus { border-color: var(--song-accent); }
        .song-list { display: grid; gap: 10px; }
        .song-card { align-items: center; background: rgba(21,25,35,.9); border: 1px solid rgba(255,255,255,.08); border-radius: 14px; display: grid; gap: 16px; grid-template-columns: 28px 48px minmax(130px, 1fr) minmax(180px, 1.2fr) 65px; padding: 10px 15px 10px 12px; transition: background .2s, transform .2s; }
        .song-card:hover { background: var(--song-panel-light); transform: translateY(-2px); }
        .song-card[hidden] { display: none; }
        .song-index, .song-meta, .song-plays { color: var(--song-muted); font-size: 12px; }
        .song-cover { border-radius: 9px; height: 48px; object-fit: cover; width: 48px; }
        .song-title { font-size: 14px; font-weight: 700; margin: 0 0 4px; }
        .song-audio { height: 34px; max-width: 100%; width: 100%; }
        .song-plays { text-align: right; }
        .song-plays strong { color: var(--song-text); display: block; font-size: 15px; }
        .song-empty { color: var(--song-muted); padding: 38px; text-align: center; }
        .now-playing { align-items: center; background: #222936; border: 1px solid rgba(30,215,96,.3); border-radius: 12px; bottom: 24px; box-shadow: 0 15px 40px rgba(0,0,0,.35); display: flex; gap: 12px; opacity: 0; padding: 11px 16px; pointer-events: none; position: fixed; right: 28px; transform: translateY(12px); transition: .25s ease; z-index: 4; }
        .now-playing.visible { opacity: 1; transform: translateY(0); }
        .now-playing-icon { color: var(--song-accent); font-size: 19px; }
        .now-playing small { color: var(--song-muted); display: block; font-size: 10px; }
        .now-playing strong { display: block; font-size: 12px; max-width: 170px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        @media (max-width: 760px) { .song-topbar, .song-section-head { align-items: flex-start; flex-direction: column; gap: 16px; } .song-search { max-width: none; width: 100%; } .song-card { grid-template-columns: 24px 44px minmax(0, 1fr); } .song-audio { grid-column: 2 / -1; width: 100%; } .song-plays { display: none; } .song-cover { height: 44px; width: 44px; } }
    </style>

    <section class="song-page" aria-labelledby="song-page-title">
        <div class="song-topbar">
            <div class="song-welcome">
                <small>Tu biblioteca musical</small>
                <h1 id="song-page-title">Bienvenido, <asp:Literal ID="litUserName" runat="server" /></h1>
            </div>
            <span class="song-count"><asp:Literal ID="litSongCount" runat="server" /> canciones disponibles</span>
        </div>

        <section class="song-hero">
            <strong>PoliMusic</strong>
            <h2>Tu música, siempre contigo.</h2>
            <p>Explora tus canciones disponibles y reproduce tu favorita.</p>
        </section>

        <section aria-labelledby="available-songs-title">
            <div class="song-section-head">
                <h2 id="available-songs-title">Canciones disponibles</h2>
                <label class="sr-only" for="songSearch">Buscar canciones</label>
                <input id="songSearch" class="song-search" type="search" placeholder="Buscar canción..." autocomplete="off" />
            </div>
            <div id="songList" class="song-list">
                <asp:Literal ID="litSongs" runat="server" />
            </div>
        </section>
    </section>

    <div id="nowPlaying" class="now-playing" aria-live="polite">
        <span class="now-playing-icon">♫</span>
        <div><small>Reproduciendo ahora</small><strong id="nowPlayingTitle">-</strong></div>
    </div>

    <script>
        (function () {
            var search = document.getElementById("songSearch");
            var cards = document.querySelectorAll(".song-card");
            var nowPlaying = document.getElementById("nowPlaying");
            var title = document.getElementById("nowPlayingTitle");

            /** @param {HTMLAudioElement} audio */
            function cardFor(audio) {
                return audio.parentNode.parentNode;
            }

            Array.prototype.forEach.call(
                document.querySelectorAll(".song-audio"),
                /** @param {HTMLAudioElement} audio */
                function (audio) {
                    audio.addEventListener("play", function () {
                        Array.prototype.forEach.call(
                            document.querySelectorAll(".song-audio"),
                            /** @param {HTMLAudioElement} other */
                            function (other) {
                                if (other !== audio) {
                                    other.pause();
                                }
                            }
                        );

                        title.textContent = cardFor(audio).querySelector(".song-title").textContent;
                        nowPlaying.classList.add("visible");
                    });

                    audio.addEventListener("ended", function () {
                        nowPlaying.classList.remove("visible");
                    });
                }
            );

            search.addEventListener("input", function () {
                var query = search.value.toLowerCase().trim();

                Array.prototype.forEach.call(cards, function (card) {
                    card.hidden = query && card.getAttribute("data-title").indexOf(query) === -1;
                });
            });
        }());
    </script>
</asp:Content>
