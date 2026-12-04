#!/usr/bin/perl
# bytes.pl <file>... -- session 20261204-2106-app-convention-sweep, contract C1.
# Reads each file as raw bytes from the WORKING TREE path given and prints
#   CR=<n> LF=<n> CRLF=<n> LONECR=<n> SPACELED=<n> TRAILWS=<n> BOM=<0|1> <OK|BAD> <file>
# LONECR is CR not followed by LF; SPACELED counts lines whose first byte is a space; TRAILWS
# counts lines ending in a space or TAB before the CRLF. A file is OK when CR == LF == CRLF,
# LONECR == 0, SPACELED == 0, TRAILWS == 0 and BOM == 0. A missing file prints MISSING.
# The last line is "TOTAL OK=<n> BAD=<n> MISSING=<n>".
use strict;
use warnings;

my ($ok, $bad, $missing) = (0, 0, 0);
for my $p (@ARGV) {
	my $f;
	unless (open $f, '<:raw', $p) {
		$missing++;
		print "MISSING $p\n";
		next;
	}
	local $/;
	my $t = <$f>;
	close $f;
	$t = '' unless defined $t;
	my $cr = () = $t =~ /\r/g;
	my $lf = () = $t =~ /\n/g;
	my $crlf = () = $t =~ /\r\n/g;
	my $lone = () = $t =~ /\r(?!\n)/g;
	my $sp = () = $t =~ /(?:\A|\n) /g;
	my $tw = () = $t =~ /[ \t]\r?\n/g;
	my $bom = substr($t, 0, 3) eq "\xEF\xBB\xBF" ? 1 : 0;
	my $good = $cr == $lf && $lf == $crlf && $lone == 0 && $sp == 0 && $tw == 0 && $bom == 0;
	$good ? $ok++ : $bad++;
	print "CR=$cr LF=$lf CRLF=$crlf LONECR=$lone SPACELED=$sp TRAILWS=$tw BOM=$bom ", ($good ? 'OK' : 'BAD'), " $p\n";
}
print "TOTAL OK=$ok BAD=$bad MISSING=$missing\n";
