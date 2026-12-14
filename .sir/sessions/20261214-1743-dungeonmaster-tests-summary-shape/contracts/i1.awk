{ t=$0; sub(/\r$/,"",t)
  if (t !~ /^[ \t]*\/\/\/($|[^\/])/) next
  sub(/^[ \t]*\/\/\//,"",t)
  body=t; sub(/^[ \t]+/,"",body); sub(/[ \t]+$/,"",body)
  if (body=="" || body ~ /^<[^<>]*>$/) next
  pre=t; sub(/[^ \t].*$/,"",pre)
  if (pre !~ /^\t\t+$/) print FILENAME ":" NR }
