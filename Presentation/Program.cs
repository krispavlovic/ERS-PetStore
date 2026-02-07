using Application.Interfaces;
using Application.Services;
using Infrastructure.Json;
using Infrastructure.Logging;
using Infrastructure.Options;
using Infrastructure.Repositories;
using Infrastructure.TestPodaci;
using Presentation;

CuvanjePodataka opcije = new CuvanjePodataka { FolderSaPodacima = "Podaci" };

// Infrastruktura

JsonFile jsonFile = new JsonFile();
TestPodaci testPodaci = new TestPodaci(opcije, jsonFile);
testPodaci.DodajTestPodatkeAkoFale();

ILogovanjeDogadjaja logovanjeDogadjaja = new LogovanjeFile(opcije);

IKorisnikRepozitorijum korisnickRepo = new KorisnikRepozitorijum(opcije, jsonFile);
ILjubimacRepozitorijum ljubimacRepo = new LjubimacRepozitorijum(opcije, jsonFile);
IRacunRepozitorijum racunRepo = new RacunRepozitorijum(opcije, jsonFile);

// Applikacioni servisi

IAutorizacijaServis autorizacijaServis = new AutorizacijaServis(korisnickRepo, logovanjeDogadjaja);
ILjubimacServis ljubimacServis = new LjubimacServis(ljubimacRepo, logovanjeDogadjaja);
IRacunServis racunServis = new FiskalniRacunServis(racunRepo);

// Prodajni servisi
DnevnaProdajaServis dnevnaProdaja = new DnevnaProdajaServis(ljubimacRepo, racunRepo, logovanjeDogadjaja);
NocnaProdajaServis nocnaProdaja = new NocnaProdajaServis(ljubimacRepo, racunRepo, logovanjeDogadjaja);
IProdajniServisIzbor izborProdaje = new ProdajniServisIzbor(dnevnaProdaja, nocnaProdaja);

// Prezentacija
MainMenu menu = new MainMenu(autorizacijaServis, ljubimacServis, racunServis, izborProdaje);
menu.Run();
