public static class IncidentReportText
{
    public static readonly string[] Headings={"Qué pasó","Cómo lo detectamos","Qué hicimos","Resultado"};
    public static string[] Sections(CooperativeIncident m,bool ticket=false)
    {
        bool complete=m.Phase==MissionPhase.Complete;
        if(m.IsPhishing) return new[]{
            "Un correo intento llevar al usuario a un acceso falso.",
            m.CurrentStep>0?"Remitente ajeno, urgencia y enlace no institucional.":"El equipo aun esta comprobando las señales del correo.",
            m.CurrentStep>2?"Se revocaron sesiones y se recupero el acceso por un canal confiable.":"La respuesta aun esta pendiente de validacion.",
            complete?"Acceso legitimo recuperado y respuesta verificada. "+m.NetScore+" puntos.":"Incidente sin resolver. "+m.NetScore+" puntos."};
        string happened=m.CurrentStep>1?"Una solicitud sin sesion obtuvo datos de varias personas en "+m.Definition.serverId+".":"El portal de matriculas registro un acceso sospechoso en "+m.Definition.serverId+".";
        string detected=m.CurrentStep>1?"El formulario cambio una orden de busqueda: se usaron datos del usuario como instrucciones.":"El Pentester debe comparar quien hizo cada solicitud y que datos recibio.";
        string action=m.CurrentStep>=6?"El Administrador pauso el portal, separo datos de instrucciones y probo la correccion.":
            m.CurrentStep>=5?"El portal esta pausado para limitar nuevos accesos. Falta corregir y verificar.":
            m.TicketState==TicketStatus.Accepted?"Reporte revisado. El Administrador debe pausar el portal afectado.":"El equipo esta reuniendo y revisando las evidencias. Aun no se ha contenido el acceso.";
        string result=complete?"La entrada sospechosa ya no altera la busqueda y el acceso legitimo funciona. "+m.NetScore+" puntos.":
            m.Phase==MissionPhase.Interrupted?"Sesion interrumpida. No se acredita una resolucion. "+m.NetScore+" puntos.":"Pendiente de verificacion por el Pentester. "+m.NetScore+" puntos.";
        if(ticket && m.Ticket.Version>0)
        {
            var t=m.Ticket;
            happened="El reporte propone: "+TicketRules.DiagnosisName(t.Diagnosis)+". Servicio: "+(t.System==0?"Matriculas":"Correo")+".";
            detected="Evidencias declaradas: "+TicketRules.EvidenceNames(t.EvidenceMask)+".";
            if(m.TicketState!=TicketStatus.Accepted) action="Propuesta: "+TicketRules.RecommendationName(t.Recommendation)+". Aun no aplicada.";
            if(!complete) result=m.TicketState==TicketStatus.Returned?"Reporte devuelto: hay que corregirlo antes de actuar.":m.TicketState==TicketStatus.Accepted?"Reporte aceptado. La resolucion sigue pendiente.":"Reporte pendiente de revision por el Administrador.";
        }
        return new[]{happened,detected,action,result};
    }
    public static string Brief(CooperativeIncident m,bool ticket=false)
    {
        var parts=Sections(m,ticket);var text=new System.Text.StringBuilder();
        for(int i=0;i<4;i++)text.AppendLine(Headings[i]+"\n"+parts[i]+"\n");
        return text.ToString();
    }
}
